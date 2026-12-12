using System;

namespace ProjectileEffectOpacity.Common.Rendering;

internal static class ShieldOpacityPolicy
{
    // Additive source factor is SourceAlpha; keep RGB unchanged to avoid
    // squaring the requested contribution. 100 is exactly neutral.
    internal static byte ScaleAlpha(byte alpha, int opacity) =>
        (byte)Math.Clamp((alpha * Math.Clamp(opacity, 0, 200) + 50) / 100, 0, 255);
}
