using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using ProjectileEffectOpacity.Common.Diagnostics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Map;

// Reviewed against the actual target assembly, not an assumed vanilla build.
// Only DrawMap call sites and the native head-only capture gates are edited.
// The ordinary native player renderer and its per-player targets are untouched.
public sealed class InvisiblePortraitSystem : ModSystem
{
    private static readonly Guid ReviewedModule = new("8805824b-0d0b-4ae4-a8c3-1512ad3fe91c");
    private const BindingFlags Methods = BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static;
    private readonly List<ILHook> hooks = new();
    private PortraitContent content;
    private bool installed;
    [ThreadStatic] private static Player capturePlayer;

    private delegate bool HeadInvisibility(bool original, ref PlayerDrawSet info);
    private delegate void MapHeadDraw(MapHeadRenderer renderer, Camera camera, Player player,
        Vector2 position, float alpha, float scale, Color borderColor, ref string hoverText);

    internal static bool IsCapture(ref PlayerDrawSet info) =>
        InvisibleMapPolicy.CaptureScope(capturePlayer != null,
            ReferenceEquals(capturePlayer, info.drawPlayer), info.headOnlyRender);

    private static bool IsCapture(Player player, bool headOnly) =>
        InvisibleMapPolicy.CaptureScope(capturePlayer != null,
            ReferenceEquals(capturePlayer, player), headOnly);

    public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

    public override void Load()
    {
        if (Main.dedServ) return;
        try
        {
            if (typeof(Main).Module.ModuleVersionId != ReviewedModule)
                throw new InvalidOperationException("unreviewed tML assembly");
            var map = RequireMethod(typeof(Main), "DrawMap", 0x060005a4, typeof(GameTime));
            var renderer = RequireMethod(typeof(LegacyPlayerRenderer), "DrawPlayerInternal", 0x060037bb,
                typeof(Camera), typeof(Player), typeof(Vector2), typeof(float), typeof(Vector2),
                typeof(float), typeof(float), typeof(float), typeof(bool));
            var head = RequireMethod(typeof(PlayerDrawLayers), "DrawPlayer_21_Head", 0x06004bb0,
                typeof(PlayerDrawSet).MakeByRefType());
            var face = RequireMethod(typeof(PlayerDrawLayers), "DrawPlayer_21_Head_TheFace", 0x06004bb5,
                typeof(PlayerDrawSet).MakeByRefType());

            hooks.Add(new ILHook(renderer, EditHeadRenderer));
            hooks.Add(new ILHook(head, il => EditHeadVisibility(il, 6)));
            hooks.Add(new ILHook(face, il => EditHeadVisibility(il, 1)));
            hooks.Add(new ILHook(map, EditMap));
            content = new PortraitContent(message => Mod.Logger.Warn("OTC native map portrait: " + message));
            Main.RunOnMainThread(() => Main.ContentThatNeedsRenderTargets.Add(content)).GetAwaiter().GetResult();
            installed = true;
            Mod.Logger.Info("OTC native map portrait: reviewed target hooks installed (4/4)");
        }
        catch (Exception ex)
        {
            Uninstall();
            Mod.Logger.Warn("OTC native map portrait unavailable; native map retained: " + ex.Message);
        }
    }

    private static MethodInfo RequireMethod(Type type, string name, int token, params Type[] parameters)
    {
        var method = type.GetMethod(name, Methods, null, parameters, null);
        if (method == null || method.MetadataToken != token || method.Module.ModuleVersionId != ReviewedModule)
            throw new InvalidOperationException("unexpected target method " + type.Name + "." + name);
        return method;
    }

    private static bool Field(Instruction i, string type, string name) =>
        i?.Operand is FieldReference f && f.DeclaringType.FullName == type && f.Name == name;

    private static bool Call(Instruction i, string type, string name) =>
        (i.OpCode == OpCodes.Call || i.OpCode == OpCodes.Callvirt) &&
        i.Operand is MethodReference m && m.DeclaringType.FullName == type && m.Name == name;

    private static void EditHeadVisibility(ILContext il, int expected)
    {
        var reads = il.Body.Instructions.Where(i => i.OpCode == OpCodes.Ldfld &&
            Field(i, "Terraria.Player", "invis")).ToArray();
        if (reads.Length != expected ||
            reads.Any(i => !Field(i.Previous, "Terraria.DataStructures.PlayerDrawSet", "drawPlayer")))
            throw new InvalidOperationException("head visibility anchors changed");

        var c = new ILCursor(il);
        foreach (var read in reads)
        {
            c.Goto(read, MoveType.After);
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<HeadInvisibility>((bool original, ref PlayerDrawSet info) =>
                original && !IsCapture(ref info));
        }
    }

    private static void EditHeadRenderer(ILContext il)
    {
        var visibility = il.Body.Instructions.Where(i =>
            Call(i, "Terraria.Player", "get_ShouldNotDraw")).ToArray();
        var rendered = il.Body.Instructions.Where(i =>
            Call(i, "Terraria.DataStructures.PlayerDrawLayers", "DrawPlayer_RenderAllLayers")).ToArray();
        var headOnly = il.Method.Parameters.Last();
        if (visibility.Length != 1 || rendered.Length != 1 ||
            headOnly.ParameterType.FullName != "System.Boolean" ||
            visibility[0].Previous?.OpCode != OpCodes.Ldarg_2)
            throw new InvalidOperationException("head renderer anchors changed");

        var c = new ILCursor(il);
        c.Goto(visibility[0], MoveType.After);
        c.Emit(OpCodes.Ldarg_2);
        c.Emit(OpCodes.Ldarg, headOnly);
        c.EmitDelegate<Func<bool, Player, bool, bool>>((original, player, onlyHead) =>
            original && !IsCapture(player, onlyHead));

        // Native DrawPlayerInternal continues into the SuperCart projectile draw
        // after its head layers. Our dedicated head capture must stop there.
        c.Goto(rendered[0], MoveType.After);
        c.Emit(OpCodes.Ldarg_2);
        c.Emit(OpCodes.Ldarg, headOnly);
        c.EmitDelegate<Func<Player, bool, bool>>(IsCapture);
        var continuation = c.DefineLabel();
        c.Emit(OpCodes.Brfalse_S, continuation);
        c.Emit(OpCodes.Ret);
        c.MarkLabel(continuation);
    }

    private void EditMap(ILContext il)
    {
        var calls = il.Body.Instructions.Where(i => i.OpCode == OpCodes.Callvirt &&
            Call(i, "Terraria.Graphics.Renderers.MapHeadRenderer", "DrawPlayerHead")).ToArray();
        // Exact reviewed overlay loop: local V_91, Main.myPlayer, beq skip.
        // Leave all other player filters and native map geometry unchanged.
        var skips = il.Body.Instructions.Where(i =>
            (i.OpCode == OpCodes.Beq || i.OpCode == OpCodes.Beq_S) &&
            i.Previous?.OpCode == OpCodes.Ldsfld &&
            Field(i.Previous, "Terraria.Main", "myPlayer") &&
            i.Previous.Previous?.Operand is VariableDefinition v && v.Index == 91 &&
            (i.Previous.Previous.OpCode == OpCodes.Ldloc || i.Previous.Previous.OpCode == OpCodes.Ldloc_S))
            .ToArray();
        if (calls.Length != 4 || skips.Length != 1 || il.Body.Variables.Count == 0 ||
            il.Body.Variables[0].VariableType.FullName != "System.String")
            throw new InvalidOperationException("map call or overlay self anchor changed");
        if (calls.Any(i => i.Operand is not MethodReference m || m.Parameters.Count != 6 ||
            m.ReturnType.FullName != "System.Void"))
            throw new InvalidOperationException("map head signature changed");

        var c = new ILCursor(il);
        c.Goto(skips[0], MoveType.Before);
        c.EmitDelegate<Func<int, int, bool>>(SkipOverlaySelf);
        c.Emit(OpCodes.Ldc_I4_1); // keep native beq target and consume identical stack shape

        foreach (var call in calls)
        {
            c.Goto(call, MoveType.Before);
            c.Remove();
            c.Emit(OpCodes.Ldloca, il.Body.Variables[0]);
            c.EmitDelegate<MapHeadDraw>(DrawMapHead);
        }
    }

    private bool SkipOverlaySelf(int index, int local) =>
        InvisibleMapPolicy.SkipOverlaySelf(index, local,
            index == local && OpacityStatistics.TryLocalPlayer(out var player) && Eligible(player));

    private static bool IsInvisible(Player player) =>
        InvisibleMapPolicy.IsInvisible(player.invis, player.setVortex, player.vortexStealthActive,
            player.shroomiteStealth, player.stealth);

    private bool Eligible(Player player)
    {
        if (!installed || content == null || content.Faulted || player == null ||
            player.whoAmI != Main.myPlayer || player.ghost ||
            Main.PlayerRenderer is not LegacyPlayerRenderer ||
            !OpacityStatistics.TryLocalPlayer(out var local) || !ReferenceEquals(local, player))
            return false;

        var config = ModContent.GetInstance<OpacityConfig>();
        Vector2 tile = player.Center / 16f;
        return config != null && InvisibleMapPolicy.UseCustomPortrait(Main.mapEnabled,
            player.active, !player.dead, IsInvisible(player), config.ShowInvisibleSelfOnMap, config.OverrideVisibleMapIcon) &&
            InvisibleMapPolicy.ValidPosition(tile.X, tile.Y, Main.maxTilesX, Main.maxTilesY);
    }

    private static Color BorderColor(OpacityConfig config, bool invisible)
    {
        Color rgb = invisible ? config.InvisibleMapBorderColor : config.VisibleMapBorderColor;
        return new Color(rgb.R, rgb.G, rgb.B, (byte)255);
    }

    private void DrawMapHead(MapHeadRenderer renderer, Camera camera, Player player,
        Vector2 position, float alpha, float scale, Color borderColor, ref string hoverText)
    {
        if (!Eligible(player))
        {
            renderer.DrawPlayerHead(camera, player, position, alpha, scale, borderColor);
            return;
        }

        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) ||
            !InvisibleMapPolicy.ValidScale(1f, scale))
            return;

        var config = ModContent.GetInstance<OpacityConfig>();
        // Native rendering is request-based; the first eligible frame may have
        // no ready texture. Never replace it with a generic pixel character.
        bool invisible = IsInvisible(player);
        bool outline = !invisible || config.InvisibleMapBorder;
        Color color = BorderColor(config, invisible);
        content.Request(player, invisible);
        if (!content.ReadyFor(player, invisible)) return;

        Main.pixelShader.CurrentTechnique.Passes[0].Apply();
        Vector2 origin = new(PortraitContent.Size / 2f);
        if (outline && content.BorderReadyFor(color))
            Main.spriteBatch.Draw(content.Border, position, null, Color.White,
                0f, origin, scale, SpriteEffects.None, 0f);
        float interior = InvisibleMapPolicy.PortraitAlpha(invisible, config.EffectiveOpacity(config.InvisibleMapOpacity, portrait: true), config.InvisibleMapPulse, Main.GameUpdateCount);
        Main.spriteBatch.Draw(content.Portrait, position, null, Color.White * interior,
            0f, origin, scale, SpriteEffects.None, 0f);

        // Reuse native minimap/fullscreen head hit bounds (28*scale with
        // +4/+2 center offset). Preserve any existing map tooltip and native
        // fullscreen player name/teammate handling after this call.
        float x = position.X + 4f - 14f * scale, y = position.Y + 2f - 14f * scale;
        if (string.IsNullOrEmpty(hoverText) && Main.mouseX >= x && Main.mouseX <= x + 28f * scale &&
            Main.mouseY >= y && Main.mouseY <= y + 28f * scale)
            hoverText = invisible ? Language.GetTextValue("Mods.ProjectileEffectOpacity.MapVisibility.SelfMarker") : player.name;
    }

    public override void OnWorldLoad() => content?.Reset();
    public override void OnWorldUnload() => content?.Reset();
    public override void Unload() => Uninstall();

    private void Uninstall()
    {
        installed = false;
        capturePlayer = null;
        var old = content;
        content = null;
        for (int i = hooks.Count - 1; i >= 0; i--)
        {
            try { hooks[i].Dispose(); }
            catch (Exception ex) { Mod.Logger.Warn("OTC native map portrait hook dispose: " + ex.GetType().Name); }
        }
        hooks.Clear();
        if (old != null)
        {
            try
            {
                Main.RunOnMainThread(() =>
                {
                    capturePlayer = null;
                    try { Main.ContentThatNeedsRenderTargets.Remove(old); }
                    catch (Exception ex) { Mod.Logger.Warn("OTC native map portrait scheduler removal: " + ex.GetType().Name); }
                    old.Dispose();
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                // Never dispose graphics resources on an arbitrary worker thread.
                Mod.Logger.Warn("OTC native map portrait main-thread cleanup: " + ex.GetType().Name);
            }
        }
    }

    // Own exactly two lazy small targets, scheduled alongside native targets.
    // No GPU readback, texture CPU pixel arrays or mutation of the native targets.
    private sealed class PortraitContent : INeedRenderTargetContent, IDisposable
    {
        internal const int Size = 84;
        private readonly Action<string> warn;
        private Player requested, owner;
        private bool requestedInvisible, ownerInvisible;
        private Color preparedBorderColor;
        private RenderTarget2D portrait, border;
        private BlendState erase;
        internal bool Faulted { get; private set; }
        public bool IsReady => owner != null && portrait != null && !portrait.IsDisposed;
        internal bool BorderReady { get; private set; }
        internal RenderTarget2D Portrait => portrait;
        internal RenderTarget2D Border => border;

        internal PortraitContent(Action<string> warning) => warn = warning;
        internal void Request(Player player, bool invisible)
        {
            requested = player;
            requestedInvisible = invisible;
        }

        internal bool ReadyFor(Player player, bool invisible) =>
            IsReady && ReferenceEquals(owner, player) && ownerInvisible == invisible;

        internal bool BorderReadyFor(Color color) =>
            BorderReady && border != null && !border.IsDisposed && preparedBorderColor == color;

        public void Reset()
        {
            requested = owner = null;
            BorderReady = false;
        }

        public void PrepareRenderTarget(GraphicsDevice device, SpriteBatch spriteBatch)
        {
            var player = requested;
            bool invisible = requestedInvisible;
            Reset();
            if (Faulted || player == null || !OpacityStatistics.TryLocalPlayer(out var local) ||
                !ReferenceEquals(local, player) || IsInvisible(player) != invisible || player.dead || player.ghost ||
                !Main.mapEnabled || Main.PlayerRenderer is not LegacyPlayerRenderer)
                return;
            var config = ModContent.GetInstance<OpacityConfig>();
            if (config == null || !InvisibleMapPolicy.UseCustomPortrait(Main.mapEnabled,
                player.active, !player.dead, invisible, config.ShowInvisibleSelfOnMap, config.OverrideVisibleMapIcon)) return;

            try
            {
                // This scheduler normally runs with the back buffer bound.
                // Never switch away from an unrelated mod's active target.
                if (device.GetRenderTargets().Length != 0)
                    throw new InvalidOperationException("unexpected active render target");
                Color color = BorderColor(config, invisible);
                Prepare(device, spriteBatch, player, !invisible || config.InvisibleMapBorder, color);
                ownerInvisible = invisible;
                preparedBorderColor = color;
                owner = player;
            }
            catch (Exception ex)
            {
                Reset();
                Faulted = true;
                warn("capture disabled for this load; native map retained: " + ex.Message);
            }
        }

        private void Prepare(GraphicsDevice device, SpriteBatch batch, Player player, bool outline, Color color)
        {
            var viewport = device.Viewport;
            var scissor = device.ScissorRectangle;
            var blend = device.BlendState;
            var depth = device.DepthStencilState;
            var raster = device.RasterizerState;
            var sampler = device.SamplerStates[0];
            var texture = device.Textures[0];

            try
            {
                EnsureTarget(ref portrait, device);
                device.Textures[0] = null;
                device.SetRenderTarget(portrait);
                device.Clear(Color.Transparent);
                batch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp,
                    DepthStencilState.None, RasterizerState.CullCounterClockwise);
                try
                {
                    var previous = capturePlayer;
                    capturePlayer = player;
                    try
                    {
                        // Identical center, scale and alpha to native DrawTheContent.
                        Main.PlayerRenderer.DrawPlayerHead(Main.Camera, player, new Vector2(Size / 2f), 1f, 1f, default);
                    }
                    finally { capturePlayer = previous; }
                }
                finally { batch.End(); }

                if (!outline) return;
                EnsureTarget(ref border, device);
                erase ??= new BlendState
                {
                    ColorSourceBlend = Blend.Zero, ColorDestinationBlend = Blend.InverseSourceAlpha,
                    AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.InverseSourceAlpha,
                    ColorBlendFunction = BlendFunction.Add, AlphaBlendFunction = BlendFunction.Add
                };
                device.Textures[0] = null;
                device.SetRenderTarget(border);
                device.Clear(Color.Transparent);
                batch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp,
                    DepthStencilState.None, RasterizerState.CullCounterClockwise);
                try
                {
                    Main.pixelShader.CurrentTechnique.Passes["ColorOnly"].Apply();
                    DrawOutline(batch, 4, Color.Black);
                    DrawOutline(batch, 2, color);
                    Main.pixelShader.CurrentTechnique.Passes[0].Apply();
                }
                finally { batch.End(); }

                // Destination-out: remove the source portrait silhouette from
                // both outline colors, leaving a ring, not a filled backing.
                batch.Begin(SpriteSortMode.Immediate, erase, SamplerState.PointClamp,
                    DepthStencilState.None, RasterizerState.CullCounterClockwise);
                try { batch.Draw(portrait, Vector2.Zero, Color.White); }
                finally { batch.End(); }
                BorderReady = true;
            }
            finally
            {
                device.Textures[0] = null;
                device.SetRenderTarget(null);
                device.Viewport = viewport;
                device.ScissorRectangle = scissor;
                Main.pixelShader.CurrentTechnique.Passes[0].Apply();
                device.BlendState = blend;
                device.DepthStencilState = depth;
                device.RasterizerState = raster;
                device.SamplerStates[0] = sampler;
                device.Textures[0] = texture != null && !texture.IsDisposed ? texture : null;
            }
        }

        private void DrawOutline(SpriteBatch batch, int radius, Color color)
        {
            for (int x = -radius; x <= radius; x += 2)
                for (int y = -radius; y <= radius; y += 2)
                    if (InvisibleMapPolicy.IsOutlineOffset(x, y, radius))
                        batch.Draw(portrait, new Vector2(x, y), color);
        }

        private void EnsureTarget(ref RenderTarget2D target, GraphicsDevice device)
        {
            if (target != null && !target.IsDisposed && ReferenceEquals(target.GraphicsDevice, device))
                return;
            if (target != null) { target.ContentLost -= TargetContentLost; target.Dispose(); }
            target = new RenderTarget2D(device, Size, Size, false, SurfaceFormat.Color,
                DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
            target.ContentLost += TargetContentLost;
        }

        private void TargetContentLost(object sender, EventArgs args) => Reset();

        public void Dispose()
        {
            Faulted = true;
            Reset();
            var oldPortrait = portrait;
            var oldBorder = border;
            var oldErase = erase;
            portrait = border = null;
            erase = null;
            void ReleaseTarget(RenderTarget2D target, string label)
            {
                if (target == null) return;
                try { target.ContentLost -= TargetContentLost; }
                catch (Exception ex) { warn(label + " event detach: " + ex.GetType().Name); }
                try { target.Dispose(); }
                catch (Exception ex) { warn(label + " dispose: " + ex.GetType().Name); }
            }
            ReleaseTarget(oldPortrait, "portrait");
            ReleaseTarget(oldBorder, "border");
            try { oldErase?.Dispose(); }
            catch (Exception ex) { warn("outline blend dispose: " + ex.GetType().Name); }
        }
    }
}
