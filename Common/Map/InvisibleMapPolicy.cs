using System;

namespace ProjectileEffectOpacity.Common.Map;

// Pure presentation policy. Does not change any player's invisibility.
internal static class InvisibleMapPolicy
{
    internal static bool ShouldDraw(bool enabled, bool mapEnabled, bool localActive, bool alive, bool invisible) =>
        enabled && mapEnabled && localActive && alive && invisible;

    internal static bool ValidPosition(float x, float y, int width, int height) =>
        float.IsFinite(x) && float.IsFinite(y) && x >= 0f && y >= 0f && x < width && y < height;

    internal static bool ValidScale(float mapScale, float drawScale) =>
        float.IsFinite(mapScale) && float.IsFinite(drawScale) && mapScale > 0f && drawScale > 0f;

    internal static float Alpha(int percent, bool pulse, ulong tick)
    {
        float high = Math.Clamp(percent, 20, 100) / 100f;
        if (!pulse) return high;
        // Three-second triangle wave at 60 update ticks/second. Never
        // flashes off; never exceeds the configured upper opacity.
        float low = Math.Max(.2f, high * .7f);
        float phase = (tick % 180UL) / 90f;
        float weight = Math.Abs(phase - 1f);
        return low + (high - low) * weight;
    }
}
