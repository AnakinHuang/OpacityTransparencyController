using Rule = ProjectileEffectOpacity.Common.Rendering.OpacityRuleCache.Rule;
using System;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.Diagnostics;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity;

public sealed class OpacityProjectile : GlobalProjectile
{
    public override bool InstancePerEntity => true;

    private bool accessorySource;
    private bool buffSource;
    private bool playerSource, dangerSource, itemSource;
    private int registeredType, aircraftParent;

    public override void SetDefaults(Projectile projectile)
    {
        registeredType = projectile.type;
        aircraftParent = 0;
        accessorySource = false;
        buffSource = playerSource = dangerSource = itemSource = false;
    }

    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        itemSource = source is EntitySource_ItemUse;
        accessorySource = source is EntitySource_ItemUse used && used.Item?.accessory == true;
        buffSource = source is EntitySource_Buff;
        dangerSource = projectile.hostile || projectile.npcProj || projectile.trap ||
            source?.Context == "TorchGod" || source is EntitySource_BossSpawn or EntitySource_WorldEvent or
                EntitySource_OldOnesArmy or AEntitySource_Tile or EntitySource_TileEntity;
        if (source is not EntitySource_Parent parent) return;
        switch (parent.Entity)
        {
            case NPC:
                dangerSource = true;
                break;
            case Player owner:
                playerSource = owner.whoAmI == projectile.owner;
                break;
            case Projectile previous:
                if (previous.TryGetGlobalProjectile<OpacityProjectile>(out var ancestor))
                {
                    dangerSource |= ancestor.dangerSource;
                    playerSource = ancestor.playerSource && projectile.owner == previous.owner;
                }
                var template = ZeroOpacityDrawing.Template(previous.type);
                dangerSource |= previous.hostile || previous.npcProj || previous.trap ||
                    ZeroOpacityDrawing.IsDangerType(previous.type) || template == null ||
                    template.hostile || template.npcProj || template.trap;
                if (!dangerSource && previous.active && previous.minion && previous.owner == projectile.owner &&
                    CalamityAircraft.Owner(previous.type) == previous.type)
                    aircraftParent = previous.type;
                break;
        }
    }

    // Never infer allegiance from owner alone. Bosses can use the local player
    // as owner during single-player fights and many tells begin with zero damage.
    internal bool IsPlayerEffect(Projectile p)
    {
        // tML can temporarily use a vanilla type while executing borrowed AI.
        if (p.type != registeredType || dangerSource || p.hostile || p.npcProj || p.trap || p.isAPreviewDummy ||
            ZeroOpacityDrawing.IsDangerType(p.type) || (uint)p.owner >= Main.maxPlayers ||
            Main.player[p.owner] is not { active: true } owner ||
            (uint)p.type >= ProjectileID.Sets.Explosive.Length || ProjectileID.Sets.Explosive[p.type])
            return false;
        if (ZeroOpacityDrawing.PvpThreat(p.owner)) return false;
        var sample = ZeroOpacityDrawing.Template(p.type);
        if (sample == null || sample.hostile || sample.npcProj || sample.trap) return false;

        // Network replicas often have no OnSpawn source. Use the registered
        // identity as additional evidence, never a user's category override.
        return (playerSource && (p.friendly || itemSource || buffSource)) ||
            ZeroOpacityDrawing.IsZenithDragon(p.type) ||
            ZeroOpacityDrawing.IsEndogenesisAttack(p.type) && (playerSource || p.friendly && sample.friendly) ||
            FargoEffects.Reviewed(p.type) && (playerSource || p.friendly && sample.friendly) ||
            (p.friendly && sample.friendly && p.damage > 0) ||
            (p.minion && sample.minion) || (p.sentry && sample.sentry) ||
            (p.aiStyle == ProjAIStyleID.Hook && sample.aiStyle == p.aiStyle) ||
            (p.type < Main.projPet.Length && Main.projPet[p.type]) ||
            (p.type < ProjectileID.Sets.LightPet.Length && ProjectileID.Sets.LightPet[p.type]) ||
            (p.whoAmI >= 0 && owner.heldProj == p.whoAmI && owner.HeldItem?.damage > 0) ||
            ExtendedDrawHooks.TryCompatibilityTarget(p, out _);
    }

    internal bool ShouldSkip(Projectile p, OpacityConfig config, bool draw)
    {
        // Never hard-skip hazards, even when the user opts into the old tint.
        if (!IsPlayerEffect(p) || !ZeroOpacityDrawing.CanSkipComposite(p.type, config)) return false;
        int opacity = Resolve(p, config, out var category, out _, verifiedPlayer: true);
        if (opacity != 0 || category is OpacityCategory.Unclassified or OpacityCategory.Excluded or
            OpacityCategory.HostileProjectiles) return false;
        if (draw && config.DebugMode)
            OpacityDiagnostics.ObserveProjectile(category, p.type, 0);
        return true;
    }

    // Exclusions, hostile and special rules, custom group, pets/minions, then manual
    // orbital/aura/hook/holdout rules and source/ownership heuristics.
    internal int Resolve(Projectile p, OpacityConfig c, out OpacityCategory category) =>
        Resolve(p, c, out category, out _);

    private int Resolve(Projectile p, OpacityConfig c, out OpacityCategory category,
        out bool nativeZeroGate, bool verifiedPlayer = false, bool fromRenderer = false)
    {
        // Only native hook/holdout classification may enable their draw skips.
        // A special target may follow the same multiplier without that identity.
        nativeZeroGate = false;
        category = OpacityCategory.Unclassified;
        if (!c.Enabled || p.type <= 0 || p.type >= ProjectileLoader.ProjectileCount)
            return 100;

        // PZ checks its live FollowOTC setting in ZenithDragon.PreDraw. It
        // owns the entire draw, including its zero-cost early return. Never
        // pre-empt that decision in DrawProjDirect or multiply its tint twice.
        bool dragon = ZeroOpacityDrawing.IsZenithDragon(p.type);
        if (dragon && !fromRenderer)
        {
            category = OpacityCategory.Excluded;
            return 100;
        }

        OpacityRuleCache.PrepareProjectiles(c);
        Rule rules = OpacityRuleCache.RulesFor(p.type);
        if ((rules & Rule.Excluded) != 0)
        {
            category = OpacityCategory.Excluded;
            return 100;
        }
        if (p.hostile)
        {
            category = OpacityCategory.HostileProjectiles;
            return c.EffectiveHostileOpacity;
        }
        if (c.ProtectCombatCues && !verifiedPlayer && !IsPlayerEffect(p))
        {
            category = OpacityCategory.Excluded;
            return 100;
        }
        if (GuardianDrawControl.TryTarget(p, out var guardian))
        {
            var decision = ExtendedDrawRegistry.Resolve(guardian, c);
            if (decision.Reason != "AutoDisabled")
            {
                // Preserve also bypasses the existing optional absolute pass.
                category = ProjectileOpacityCategoryPolicy.ForSpecial(guardian, decision, p.owner == Main.myPlayer);
                return decision.Opacity;
            }
        }
        // A successfully matched compatibility target uses the same basis for
        // its ordinary sprite and the independent draw color. Auto-off without
        // an explicit rule restores ordinary classification, not gameplay.
        if (ExtendedDrawHooks.TryCompatibilityTarget(p, out var compatibility))
        {
            bool artifact = compatibility == ExtendedDrawTarget.ProfanedGuardians &&
                ProfanedShieldDrawHooks.UsesArtifactRule(p.owner, c);
            var decision = ExtendedDrawRegistry.Resolve(compatibility, c, artifact: artifact);
            if (decision.Reason != "AutoDisabled")
            {
                category = ProjectileOpacityCategoryPolicy.ForSpecial(compatibility, decision, p.owner == Main.myPlayer);
                return decision.Opacity;
            }
        }
        bool endogenesis = ZeroOpacityDrawing.IsEndogenesisAttack(p.type);
        if (dragon || endogenesis)
        {
            var target = dragon ? ExtendedDrawTarget.ZenithDragon : ExtendedDrawTarget.EndogenesisAttacks;
            // A manual special rule wins. Otherwise respect a custom projectile
            // group before applying the summon default, as for the body.
            if (ExtendedDrawRegistry.FindRule(target, c) != null)
            {
                var decision = ExtendedDrawRegistry.Resolve(target, c);
                category = ProjectileOpacityCategoryPolicy.ForSpecial(target, decision, p.owner == Main.myPlayer);
                return decision.Opacity;
            }
        }
        // A deliberate per-type override beats broad automatic groups, including
        // minions and pets. Keep hostile tells and dedicated draw rules separate.
        if ((rules & Rule.Custom) != 0)
        {
            category = OpacityCategory.CustomProjectiles;
            return c.EffectiveOpacity(c.CustomProjectiles);
        }
        // Calamity assigns Summon damage after NewProjectile returns. Check
        // it here, and only carry direct ammo ancestry, never arbitrary hits.
        int aircraft = aircraftParent > 0 ? aircraftParent : CalamityAircraft.Owner(p.type);
        if (aircraft > 0 && aircraft != p.type && p.friendly && p.DamageType == DamageClass.Summon &&
            !OpacityRuleCache.IsExcludedProjectile(aircraft) && (verifiedPlayer || IsPlayerEffect(p)))
        {
            var target = CalamityAircraft.Target(aircraft);
            if (target != ExtendedDrawTarget.None && ExtendedDrawRegistry.FindRule(target, c) != null)
            {
                var decision = ExtendedDrawRegistry.Resolve(target, c);
                category = ProjectileOpacityCategoryPolicy.ForSpecial(target, decision, p.owner == Main.myPlayer);
                return decision.Opacity;
            }
            if (c.AutoExtendedDrawing)
            {
                category = OpacityCategory.Minions;
                return c.EffectiveOpacity(c.Minions);
            }
        }
        if (p.type < ProjectileID.Sets.LightPet.Length && ProjectileID.Sets.LightPet[p.type])
        {
            category = OpacityCategory.LightPets;
            return c.EffectiveOpacity(c.LightPets);
        }
        if (p.minion || p.sentry || p.minionSlots > 0f || dragon ||
            (endogenesis && c.AutoExtendedDrawing) || RenderOpacity.IsWhip(p))
        {
            category = OpacityCategory.Minions;
            return c.EffectiveOpacity(c.Minions);
        }
        var group = FargoEffects.Category(p.type, c);
        if (group == OpacityCategory.Unclassified && p.type < Main.projPet.Length && Main.projPet[p.type])
        {
            category = OpacityCategory.Pets;
            return c.EffectiveOpacity(c.Pets);
        }
        if ((rules & Rule.Orbital) != 0)
        {
            category = OpacityCategory.AccessoryOrbitals;
            return c.EffectiveOpacity(c.AccessoryOrbitals);
        }
        if ((rules & Rule.Aura) != 0)
        {
            category = OpacityCategory.AuraEffects;
            return c.EffectiveOpacity(c.AuraEffects);
        }
        if (p.aiStyle == ProjAIStyleID.Hook || (rules & Rule.Hook) != 0)
        {
            category = OpacityCategory.GrapplingHooks;
            nativeZeroGate = true;
            return c.EffectiveOpacity(c.GrapplingHooks);
        }
        switch (group)
        {
            case OpacityCategory.AccessoryOrbitals:
                category = group;
                return c.EffectiveOpacity(c.AccessoryOrbitals);
            case OpacityCategory.AuraEffects:
                category = group;
                return c.EffectiveOpacity(c.AuraEffects);
            case OpacityCategory.Minions:
                category = group;
                return c.EffectiveOpacity(c.Minions);
            case OpacityCategory.ArmorSetEffects:
                category = group;
                return c.EffectiveOpacity(c.ArmorSetEffects);
        }
        bool held = p.owner >= 0 && p.owner < Main.maxPlayers &&
            Main.player[p.owner].active && Main.player[p.owner].heldProj == p.whoAmI;
        bool inferred = group == OpacityCategory.WeaponAppearance && (uint)p.owner < Main.maxPlayers;
        if (held || inferred || (rules & Rule.Weapon) != 0)
        {
            // Automatic holdouts belong to a damaging held item. Manual types
            // cover custom weapons not using Player.heldProj.
            var item = held || inferred ? Main.player[p.owner].HeldItem : null;
            if ((rules & Rule.Weapon) != 0 || inferred || item?.damage > 0)
            {
                OpacityRuleCache.PrepareEquipment(c);
                if (item != null && OpacityRuleCache.IsExcludedWeapon(item.type))
                {
                    category = OpacityCategory.Excluded;
                    return 100;
                }
                category = OpacityCategory.WeaponAppearance;
                nativeZeroGate = true;
                return c.EffectiveOpacity(c.WeaponAppearance);
            }
        }
        if (p.owner >= 0 && p.owner < Main.maxPlayers)
        {
            if (buffSource && p.damage == 0)
            {
                category = OpacityCategory.AuraEffects;
                return c.EffectiveOpacity(c.AuraEffects);
            }
            if (accessorySource)
            {
                category = OpacityCategory.AccessoryOrbitals;
                return c.EffectiveOpacity(c.AccessoryOrbitals);
            }
            if (p.friendly && p.damage == 0)
            {
                category = OpacityCategory.AuraEffects;
                return c.EffectiveOpacity(c.AuraEffects);
            }
            if (p.friendly)
            {
                bool own = p.owner == Main.myPlayer;
                category = own ? OpacityCategory.OwnProjectiles : OpacityCategory.OtherProjectiles;
                return own ? c.EffectiveOpacity(c.OwnProjectiles) : c.EffectiveOpacity(c.OtherProjectiles);
            }
        }
        return 100;
    }

    internal int ResolveForDraw(Projectile projectile, OpacityConfig config) =>
        ResolveForDraw(projectile, config, out _);

    internal int ResolveForDraw(Projectile projectile, OpacityConfig config, out OpacityCategory category, bool fromRenderer = false)
    {
        int opacity = Math.Clamp(Resolve(projectile, config, out category, out _, fromRenderer: fromRenderer), 0, 200);
        if (config.DebugMode)
            OpacityDiagnostics.ObserveProjectile(category, projectile.type, opacity);
        return opacity;
    }

    public override bool PreDrawExtras(Projectile projectile)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        // Native chains bypass GetAlpha. Zero can suppress their native extras
        // without replacing chain geometry or mutating lighting.
        return !config.Enabled || config.EffectiveOpacity(config.GrapplingHooks) > 0 ||
            (!config.ProtectCombatCues && !IsPlayerEffect(projectile)) ||
            Resolve(projectile, config, out var category, out bool nativeZeroGate) > 0 ||
            !nativeZeroGate || category != OpacityCategory.GrapplingHooks;
    }

    public override bool PreDraw(Projectile projectile, ref Color lightColor)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (config.Enabled && !config.ProtectCombatCues && !IsPlayerEffect(projectile)) return true;
        // These attacks have custom PreDraw paths. Zero is a visibility
        // setting even when the optional whole-draw optimisation is off.
        if (config.Enabled && ZeroOpacityDrawing.IsEndogenesisAttack(projectile.type) &&
            ResolveForDraw(projectile, config) == 0)
            return false;
        // Skip only matched bodies at zero. Their positive values go through
        // GetAlpha, so the lighting input must not be scaled here.
        if (config.Enabled && (GuardianDrawControl.TryTarget(projectile, out var guardian) ||
            (ExtendedDrawHooks.TryCompatibilityTarget(projectile, out guardian) &&
             guardian is ExtendedDrawTarget.ProfanedGuardians or ExtendedDrawTarget.Ares)) &&
            (config.AutoExtendedDrawing || ExtendedDrawRegistry.FindRule(guardian, config) != null ||
             (guardian == ExtendedDrawTarget.ProfanedGuardians && ProfanedShieldDrawHooks.UsesArtifactRule(projectile.owner, config))) &&
            Resolve(projectile, config, out var guardianCategory) == 0 &&
            guardianCategory != OpacityCategory.Excluded)
        {
            if (guardian != ExtendedDrawTarget.Ares)
                GuardianDrawControl.ObserveZero(config, guardian);
            return false;
        }
        if (!config.Enabled || (config.EffectiveOpacity(config.GrapplingHooks) > 0 && config.EffectiveOpacity(config.WeaponAppearance) > 0))
            return true;
        int opacity = Resolve(projectile, config, out var category, out bool nativeZeroGate);
        bool draw = opacity > 0 || !nativeZeroGate || category is not (OpacityCategory.GrapplingHooks or OpacityCategory.WeaponAppearance);
        if (!draw && config.DebugMode)
            OpacityDiagnostics.ObserveProjectile(category, projectile.type, 0);
        return draw;
    }

    // Rendering approach adapted from FargoGlobalProjectile.GetAlpha (MIT).
    // See THIRD-PARTY-NOTICES.md for attribution.
    public override Color? GetAlpha(Projectile projectile, Color lightColor)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (Main.dedServ || !config.Enabled)
            return null;

        if (AppearanceDrawHooks.WantsFinalPass(config) && AppearanceDrawHooks.FinalProjectileAvailable)
            return null;

        int opacity = ResolveForDraw(projectile, config);
        // Preserve the exact native path for excluded and neutral settings.
        if (opacity == 100)
            return null;
        if (opacity == 0)
            return Color.Transparent;

        float multiplier = opacity / 100f;
        Color? customColor = projectile.ModProjectile?.GetAlpha(lightColor);
        return customColor.HasValue
            ? customColor.Value * multiplier
            : lightColor * projectile.Opacity * multiplier;
    }
}
