using System;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// This hook surrounds the complete draw, including Extras, PreDraw and PostDraw.
// Skipping PreDraw alone still runs PostDraw and can unbalance another mod's
// shader or scale save/restore pair. No update, hit, network or NPC hooks.
public sealed class ZeroOpacityDrawing : ModSystem
{
    private delegate void Original(Main game, Projectile projectile);
    private delegate void Detour(Original original, Main game, Projectile projectile);
    private Hook drawHook;
    private static int dragon = -1, coil = -1, endoBody = -1, endoLimbs = -1;
    private static int endoBeam = -1, endoIce = -1, endoFire = -1;
    internal static bool IsEndogenesisAttack(int type) =>
        type > 0 && (type == endoBeam || type == endoIce || type == endoFire);
    private static bool[] protectedTypes = Array.Empty<bool>();
    private static Projectile[] templates = Array.Empty<Projectile>();
    private static int draws, dust, particles, equipment, rings;

    internal static bool HasSamples => (draws | dust | particles | equipment | rings) != 0;
    internal static void ResetSamples() => draws = dust = particles = equipment = rings = 0;
    internal static string SampleSummary() =>
        $"zeroDraws={draws} equipmentDraws={equipment} infernoRings={rings} dustSpawnsSkipped={dust} particleSpawnsSkipped={particles}";
    internal static void ObserveRing() => rings++;
    internal static bool PvpThreat(int id) => id != Main.myPlayer && (uint)id < Main.maxPlayers &&
        Main.player[id] is { hostile: true } owner && Main.LocalPlayer is { hostile: true } local &&
        (owner.team == 0 || owner.team != local.team);

    internal static void ObserveEquipment(int count) => equipment += count;
    internal static bool IsZenithDragon(int type) => type > 0 && type == dragon;

    // Registered names only ever add protection. Keep the cost of scanning
    // namespaces off the draw path. In particular Calamity has neutral boss
    // lines and environmental warnings before their damaging phases.
    internal static bool IsDangerType(int type) =>
        (uint)type >= protectedTypes.Length || protectedTypes[type];

    // Resolve each template lazily. ContentSamples can finish loading after
    // some mod setup callbacks. Ownership and live combat flags stay dynamic.
    internal static Projectile Template(int type)
    {
        if ((uint)type >= templates.Length) return null;
        return templates[type] ??= ContentSamples.ProjectilesByType.TryGetValue(type, out var sample) ? sample : null;
    }

    private static bool IsCue(ModProjectile mod)
    {
        if (mod == null) return false;
        if (FargoEffects.Cue(mod.Type)) return true;
        if (FargoEffects.BossDrop(mod)) return false;
        if (mod.Name.Contains("Telegraph", StringComparison.OrdinalIgnoreCase) ||
            mod.Name.Contains("Warning", StringComparison.OrdinalIgnoreCase) ||
            mod.Name.EndsWith("Hostile", StringComparison.OrdinalIgnoreCase)) return true;
        string ns = mod.GetType().Namespace;
        if (ns == null) return false;
        foreach (string part in ns.Split('.'))
            if (part is "Boss" or "Bosses" or "BossMinions" or "Enemy" or "Enemies" or "Hostile" or
                "NPCs" or "Telegraphs" or "Traps" or "Environment") return true;
        return false;
    }

    private static int Find(string mod, string name) =>
        ModContent.TryFind<ModProjectile>(mod, name, out var value) ? value.Type : -1;

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        protectedTypes = new bool[ProjectileLoader.ProjectileCount];
        templates = new Projectile[protectedTypes.Length];
        FargoEffects.Prepare(protectedTypes.Length);
        CalamityAircraft.Prepare();
        foreach (int type in new[] { ProjectileID.CultistRitual, ProjectileID.CultistBossParticle,
            ProjectileID.SandnadoHostileMark, ProjectileID.HallowBossDeathAurora, ProjectileID.PhantasmalDeathray,
            ProjectileID.PhantasmalSphere, ProjectileID.SaucerDeathray, ProjectileID.CultistBossLightningOrb })
            protectedTypes[type] = true;
        for (int i = ProjectileID.Count; i < protectedTypes.Length; i++)
            protectedTypes[i] = IsCue(ProjectileLoader.GetProjectile(i));
        dragon = Find("ProjectZenith", "ZenithDragon");
        coil = Find("CalamityMod", "TeslaAura");
        endoBody = Find("CalamityMod", "EndoCooperBody");
        endoLimbs = Find("CalamityMod", "EndoCooperLimbs");
        endoBeam = Find("CalamityMod", "EndoBeam");
        endoIce = Find("CalamityMod", "EndoIceShard");
        endoFire = Find("CalamityMod", "EndoFire");
        try
        {
            drawHook = new Hook(typeof(Main).GetMethod(nameof(Main.DrawProjDirect), new[] { typeof(Projectile) }),
                (Detour)Draw);
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("OTC: complete projectile draw skip unavailable, retaining color controls. " + ex.GetType().Name);
        }
    }

    // These projectiles have an independently controlled callback. Never
    // swallow a visible, preserved or unsupported secondary pass with the body.
    internal static bool CanSkipComposite(int type, OpacityConfig config)
    {
        if (type == coil) return ExtendedDrawRegistry.Resolve(ExtendedDrawTarget.Tesla, config).Opacity == 0;
        if (type == endoBody || type == endoLimbs)
            return ExtendedDrawRegistry.Resolve(ExtendedDrawTarget.EndogenesisGlow, config).Opacity == 0;
        return true;
    }

    private static void Draw(Original original, Main game, Projectile projectile)
    {
        if (!Skip(projectile, Effect.Draw)) original(game, projectile);
    }

    internal static bool SkipDraw(Projectile p) => Skip(p, Effect.Draw);
    internal static bool SkipAuraDust(Player owner) =>
        Main.dust != null && Main.dust.Length > Main.maxDust && Main.dust[Main.maxDust] != null &&
        SkipAura(owner, true);
    internal static bool SkipAuraParticle(Player owner) => SkipAura(owner, false);
    private static bool SkipAura(Player owner, bool isDust)
    {
        if (Main.dedServ || Main.gameMenu || owner == null || !owner.active || owner.dead ||
            (uint)owner.whoAmI >= Main.maxPlayers || !ReferenceEquals(Main.player[owner.whoAmI], owner) ||
            PvpThreat(owner.whoAmI)) return false;
        var c = ModContent.GetInstance<OpacityConfig>();
        if (!c.Enabled || !c.AutoExtendedDrawing || !c.SkipZeroOpacityDraws || !c.SuppressHiddenParticles ||
            c.EffectiveOpacity(c.AuraEffects) != 0) return false;
        if (c.DebugMode)
        {
            if (isDust) dust++;
            else particles++;
        }
        return true;
    }

    private enum Effect { Draw, Dust, Particle }

    internal static bool SkipDust(Projectile projectile) =>
        Main.dust != null && Main.dust.Length > Main.maxDust && Main.dust[Main.maxDust] != null &&
        Skip(projectile, Effect.Dust);
    internal static bool SkipParticle(Projectile projectile) => Skip(projectile, Effect.Particle);

    private static bool Skip(Projectile p, Effect effect)
    {
        if (Main.dedServ || Main.gameMenu || p == null || !p.active || p.hostile || p.npcProj || p.trap ||
            p.type <= 0 || p.type >= ProjectileLoader.ProjectileCount) return false;
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.Enabled || !config.SkipZeroOpacityDraws ||
            (effect != Effect.Draw && !config.SuppressHiddenParticles)) return false;

        OpacityRuleCache.PrepareProjectiles(config);
        if (!OpacityRuleCache.MayHaveHiddenProjectiles || OpacityRuleCache.IsExcludedProjectile(p.type) ||
            !p.TryGetGlobalProjectile<OpacityProjectile>(out var global) ||
            !global.ShouldSkip(p, config, effect == Effect.Draw)) return false;

        if (config.DebugMode)
        {
            if (effect == Effect.Draw) draws++;
            else if (effect == Effect.Dust) dust++;
            else particles++;
        }
        return true;
    }

    public override void Unload()
    {
        FargoEffects.Clear();
        CalamityAircraft.Clear();
        protectedTypes = Array.Empty<bool>();
        templates = Array.Empty<Projectile>();
        RenderOpacity.ApparitionWhip = null;
        dragon = coil = endoBody = endoLimbs = endoBeam = endoIce = endoFire = -1;
        ResetSamples();
        try { drawHook?.Dispose(); }
        catch (Exception ex) { Mod.Logger.Warn("OTC: projectile draw hook detach failed. " + ex.GetType().Name); }
        finally { drawHook = null; }
    }
}
