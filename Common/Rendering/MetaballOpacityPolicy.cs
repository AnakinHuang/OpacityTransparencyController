using System;

namespace ProjectileEffectOpacity.Common.Rendering;

internal static class MetaballOpacityPolicy
{
    internal const string TargetType = "CalamityMod.Graphics.Metaballs.VoidGeneratorMetaball";
    internal const string StableId = "CalamityMod/VoidGeneratorMetaball.CompositeColor";

    // Only the shared preparation path has the supported composite layout.
    internal static bool InheritsShader(Type target, Type baseType, Type declaringType) =>
        baseType != null && target?.BaseType == baseType && declaringType == baseType;
}
