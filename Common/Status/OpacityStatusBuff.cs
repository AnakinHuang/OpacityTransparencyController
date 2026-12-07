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
        tip = "[c/BDA3F5:" + OpacityStatistics.L("Title") + "]\n" +
            OpacityStatistics.StatusSummary() + "\n" + tip + "\n" +
            "[c/E3C989:" + OpacityStatistics.L("SourceMod") + "]\n" + Mod.DisplayName;
    }

    // Keep native drawing inherited: SBM rejects unreviewed PreDraw/PostDraw
    // overrides even if they are passive diagnostics or disabled at runtime.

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
