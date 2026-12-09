using Microsoft.Xna.Framework;
using System;
using ProjectileEffectOpacity.Common.UI;
using Terraria;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common;

// Optional data-only integration; no references to LMC assemblies.
public sealed class LiveConfigCompatibility : ModSystem
{
    public override void PostSetupContent()
    {
        if (Main.dedServ || !ModLoader.TryGetMod("LiveModConfig", out Mod lmc)) return;
        try
        {
            if (lmc.Call("GetScalarEditorApiVersion") is int scalarVersion && scalarVersion == 1 &&
                lmc.Call("RegisterScalarEditor", Mod, typeof(OpacityAdjustmentElement), typeof(int)) is not true)
                Mod.Logger.Warn("[OTC] LMC scalar editor registration rejected");
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[OTC] LMC optional scalar registration unavailable: " + ex.GetType().Name);
        }
        // RGB map border editor uses the same native scalar Color contract.
        // Independent failure boundary: integer editor/panel still register.
        try
        {
            if (lmc.Call("GetScalarEditorApiVersion") is int colorVersion && colorVersion == 1 &&
                lmc.Call("RegisterScalarEditor", Mod, typeof(MapBorderColorElement), typeof(Color)) is not true)
                Mod.Logger.Warn("[OTC] LMC map border color editor registration rejected");
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[OTC] LMC optional color registration unavailable: " + ex.GetType().Name);
        }
        try
        {
            bool v2 = false;
            try { v2 = lmc.Call("GetReadOnlyPanelApiVersionV2") is int typed && typed == 2; }
            catch (Exception) { /* Older consumer; retain V1. */ }
            if (v2)
            {
                if (lmc.Call("RegisterReadOnlyPanelV2", Mod, "OpacityStatistics",
                    "Mods.ProjectileEffectOpacity.Statistics.Title", new[] { nameof(OpacityConfig) },
                    "GetStatisticsRowsV1", "GetStatisticsRowsV2") is not true)
                    Mod.Logger.Warn("[OTC] LMC V2 read-only registration rejected");
            }
            else if (lmc.Call("GetReadOnlyPanelApiVersion") is int version && version == 1 &&
                lmc.Call("RegisterReadOnlyPanel", Mod, "OpacityStatistics",
                    "Mods.ProjectileEffectOpacity.Statistics.Title", new[] { nameof(OpacityConfig) },
                    "GetStatisticsRowsV1") is not true)
                Mod.Logger.Warn("[OTC] LMC read-only panel registration rejected");
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[OTC] LMC optional registration unavailable: " + ex.GetType().Name);
        }
    }
}
