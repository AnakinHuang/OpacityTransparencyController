using System;

namespace ProjectileEffectOpacity.Common.Rendering;

internal static class ExtendedDrawPolicy
{
    internal static int Resolve(bool master, bool enabled, bool protectedEffect, int requested) =>
        !master || !enabled || protectedEffect ? 100 : Math.Clamp(requested, 0, 200);

    internal static float Scale(float original, int opacity) =>
        opacity == 100 ? original : opacity == 0 ? 0f : original * (opacity / 100f);
}
