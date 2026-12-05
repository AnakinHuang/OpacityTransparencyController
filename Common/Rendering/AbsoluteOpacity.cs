using System;
using Microsoft.Xna.Framework;

namespace OpacityTransparencyController.Common.Rendering;

// Experimental replacement of the draw color's alpha, not GPU output alpha.
// Terraria's normal AlphaBlend path expects premultiplied RGB. Recover an
// approximate straight color from nonzero alpha, then apply the new target.
// An additive color (A=0, RGB!=0) has no recoverable original alpha; use its
// existing RGB. A fully transparent black color has no recoverable tint.
internal static class AbsoluteOpacity
{
    internal static Color Replace(Color color, int percent)
    {
        percent = Math.Clamp(percent, 0, 200);
        if (percent == 0 || color == Color.Transparent)
            return Color.Transparent;

        int alpha = (Math.Min(percent, 100) * 255 + 50) / 100;
        int sourceAlpha = color.A == 0 ? 255 : color.A;
        return new Color(Channel(color.R, sourceAlpha, percent),
            Channel(color.G, sourceAlpha, percent),
            Channel(color.B, sourceAlpha, percent), (byte)alpha);
    }

    private static byte Channel(byte value, int sourceAlpha, int percent)
    {
        int straight = Math.Min(255, (value * 255 + sourceAlpha / 2) / sourceAlpha);
        return (byte)Math.Min(255, (straight * percent + 50) / 100);
    }
}
