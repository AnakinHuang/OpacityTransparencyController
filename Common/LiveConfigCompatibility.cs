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
        try
        {
            if (lmc.Call("GetReadOnlyPanelApiVersion") is int version && version == 1 &&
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
