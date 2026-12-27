using System;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;
using ProjectileEffectOpacity.Common.Diagnostics;

namespace ProjectileEffectOpacity.Common.Rendering;

public sealed partial class HiddenParticleSpawns
{
    // Calamity 2.2.4 emits The Bee's trail from a shared GlobalProjectile.AI.
    // Only the matching full-health branch
    // ending in NewDustDirect(91) / noGravity is allowed to change.
    private void InstallBee(Mod calamity, ref int dustSites)
    {
        try
        {
            var type = calamity.Code.GetType("CalamityMod.Projectiles.CalamityGlobalProjectile");
            var method = type?.GetMethod(nameof(GlobalProjectile.AI), Instance, null,
                new[] { typeof(Projectile) }, null);
            if (method == null || method.ReturnType != typeof(void) || method.ContainsGenericParameters ||
                !typeof(GlobalProjectile).IsAssignableFrom(type)) throw new MissingMethodException();
            bool matched = false;
            var hook = new ILHook(method, il => { matched = PatchBee(il); });
            if (!matched)
            {
                hook.Dispose();
                Mod.Logger.Warn("OTC: unmatched The Bee trail. Keeping the original particles.");
                return;
            }
            hooks.Add(hook);
            dustSites++;
            Mod.Logger.Info("[OTC][BEE] matched one full-health projectile trail");
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("OTC: The Bee trail unchanged. " + ex.GetType().Name);
        }
    }

    private static bool PatchBee(ILContext il)
    {
        Instruction call = null;
        foreach (var op in il.Body.Instructions)
        {
            if (op.OpCode != OpCodes.Ldfld || op.Operand is not FieldReference field ||
                field.Name != "theBee" || field.DeclaringType.FullName != "CalamityMod.CalPlayer.CalamityPlayer")
                continue;
            var jump = op.Next;
            if (call != null || jump == null || (jump.OpCode != OpCodes.Brfalse && jump.OpCode != OpCodes.Brfalse_S))
                return false;
            var end = jump.Operand is ILLabel label ? label.Target : jump.Operand as Instruction;
            if (end == null) return false;
            bool health = false, shield = false, dust91 = false;
            for (var ins = jump.Next; ins != end; ins = ins.Next)
            {
                if (ins == null) return false;
                if (ins.Operand is FieldReference f && f.Name == "statLifeMax2") health = true;
                if (ins.MatchLdcI4(91)) dust91 = true;
                if (ins.Operand is not MethodReference m) continue;
                if (m.Name == "get_HasAnyEnergyShield") shield = true;
                if (!DustCall(m)) continue;
                if (!health || !shield || !dust91 || call != null || m.Name != "NewDustDirect" ||
                    ins.OpCode != OpCodes.Call || ins.Next == null || !ins.Next.MatchLdcI4(1) ||
                    ins.Next.Next?.OpCode != OpCodes.Stfld ||
                    ins.Next.Next.Operand is not FieldReference flag || flag.DeclaringType.FullName != "Terraria.Dust" ||
                    flag.Name != "noGravity" || ins.Next.Next.Next != end) return false;
                call = ins;
            }
        }
        if (call == null) return false;
        // Keep all argument evaluation, random rolls, damage and shields in
        // Calamity. The additional argument is the projectile being updated.
        var c = new ILCursor(il);
        c.Goto(call, MoveType.AfterLabel);
        c.Remove();
        c.Emit(OpCodes.Ldarg_1);
        c.EmitDelegate<Func<Vector2,int,int,int,float,float,int,Color,float,Projectile,Dust>>(BeeTrail);
        return true;
    }

    internal static int BeeOpacity(Projectile shot, OpacityConfig config)
    {
        if (!config.Enabled || Main.dedServ || Main.gameMenu || shot is not { active: true } ||
            shot.owner != Main.myPlayer || !shot.TryGetGlobalProjectile<OpacityProjectile>(out var global) ||
            !global.IsPlayerEffect(shot)) return 100;
        int parent = global.Resolve(shot, config, out var category);
        if (category is OpacityCategory.Excluded or OpacityCategory.HostileProjectiles or
            OpacityCategory.Unclassified) return 100;
        var decision = ExtendedDrawRegistry.Resolve(ExtendedDrawTarget.TheBee, config);
        if (decision.Reason == "AutoDisabled") return 100;
        var rule = ExtendedDrawRegistry.FindRule(ExtendedDrawTarget.TheBee, config);
        // Each value already includes the global multiplier. Never apply it twice.
        return rule == null || rule.Mode == ExtendedDrawMode.FollowDefault
            ? Math.Min(parent, decision.Opacity) : decision.Opacity;
    }

    private static Dust BeeTrail(Vector2 position, int width, int height, int type, float x, float y,
        int alpha, Color color, float scale, Projectile shot)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        int opacity = BeeOpacity(shot, config);
        if (opacity == 0 && config.SkipZeroOpacityDraws && config.SuppressHiddenParticles &&
            Main.dust != null && Main.dust.Length > Main.maxDust && Main.dust[Main.maxDust] != null)
            return Main.dust[Main.maxDust];
        var dust = Dust.NewDustDirect(position, width, height, type, x, y, alpha, color, scale);
        if (opacity != 100 && dust.active && !ReferenceEquals(dust, Main.dust[Main.maxDust]))
        {
            dust.alpha = 255 - Math.Clamp((255 - dust.alpha) * opacity / 100, 0, 255);
            dust.scale *= MathF.Sqrt(opacity / 100f);
        }
        return dust;
    }
}
