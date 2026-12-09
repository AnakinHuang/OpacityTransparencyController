using Terraria;
using Terraria.ModLoader;
using ProjectileEffectOpacity.Common.Diagnostics;

namespace ProjectileEffectOpacity.Common.Status;

// Real native, presentation-only Buff. The texture is an exact copy of
// the series small icon, packaged as a normal tML asset.
public sealed class OpacityStatusBuff : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.buffNoSave[Type] = true;
        Main.buffNoTimeDisplay[Type] = true;
        Main.debuff[Type] = false;
        Main.vanityPet[Type] = false;
        Main.lightPet[Type] = false;
    }

    public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
    {
        if (!OpacityStatistics.TryLocalPlayer(out Player player) || player.dead) return;
        tip = OpacityStatistics.StatusSummary() + (string.IsNullOrEmpty(tip) ? "" : "\n[c/AAAAAA:" + tip + "]");
    }

    // Keep native drawing inherited; the native hover chain remains available
    // both standalone and when SBM supplies the presentation shell.

    public override bool RightClick(int buffIndex)
    {
        // SBM handles its own committed status cells; native RightClick is
        // the standalone/fallback path. Do not guess from global HUD state.
        if (OpacityStatisticsUISystem.CanUseKeys() &&
            OpacityStatistics.TryLocalPlayer(out Player p) && !p.dead &&
            ModContent.GetInstance<OpacityConfig>().ShowStatusBuff &&
            buffIndex >= 0 && buffIndex < p.buffType.Length && buffIndex < p.buffTime.Length &&
            p.buffType[buffIndex] == Type && p.buffTime[buffIndex] > 0)
            ModContent.GetInstance<OpacityStatisticsUISystem>().Toggle();
        return false;
    }
}
