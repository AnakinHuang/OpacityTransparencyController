using System;

namespace ProjectileEffectOpacity.Common.Rendering;

// Pure bounded percentages. Sync changes bases; scaling never writes them.
internal static class GlobalOpacityPolicy
{
    internal static int Clamp(int value, bool portrait = false) =>
        Math.Clamp(value, portrait ? 20 : 0, portrait ? 100 : 200);

    internal static int Scale(int value, bool enabled, int scale, bool portrait = false)
    {
        int basis = Clamp(value, portrait);
        if (!enabled) return basis;
        // Nonnegative integer half-up rounding; bounded operands avoid overflow.
        return Clamp((basis * Clamp(scale) + 50) / 100, portrait);
    }
}
