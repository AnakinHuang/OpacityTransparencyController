using System;

namespace ProjectileEffectOpacity.Common.Rendering;

internal static class MetaballOpacityPolicy
{
    internal const string TargetType = "CalamityMod.Graphics.Metaballs.VoidGeneratorMetaball";
    internal const string StableId = "CalamityMod/VoidGeneratorMetaball.CompositeColor";

    // Public reference sources are 2.2.2; 2.2.4 is the author's candidate.
    // Both still require an exact runtime IL match.
    internal static bool CandidateVersion(Version version) =>
        version != null && version.Major == 2 && version.Minor == 2 &&
        (version.Build == 2 || version.Build == 4);

    internal static int Resolve(OpacityConfig config, bool exactTarget, bool excluded) =>
        ExtendedDrawPolicy.Resolve(config.Enabled, config.ExperimentalMetaballEnabled,
            !exactTarget || excluded, config.ExperimentalVoidFieldOpacity);
}
