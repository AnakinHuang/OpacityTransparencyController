using System;

namespace ProjectileEffectOpacity.Common.Map;

// Pure presentation policy. Does not change any player's invisibility.
internal static class InvisibleMapPolicy
{
    internal static bool IsInvisible(bool invis, bool vortex, bool vortexActive, bool shroomite, float stealth) =>
        invis || (vortex && vortexActive) || (shroomite && stealth >= 0f && stealth < 1f);

    internal static bool ShouldDraw(bool enabled, bool mapEnabled, bool localActive, bool alive, bool invisible) =>
        enabled && mapEnabled && localActive && alive && invisible;

    internal static bool UseCustomPortrait(bool mapEnabled, bool localActive, bool alive,
        bool invisible, bool showInvisible, bool overrideVisible) =>
        mapEnabled && localActive && alive && (invisible ? showInvisible : overrideVisible);

    internal static float PortraitAlpha(bool invisible, int percent, bool pulse, ulong tick) =>
        invisible ? Alpha(percent, pulse, tick) : 1f;

    internal static bool ValidPosition(float x, float y, int width, int height) =>
        float.IsFinite(x) && float.IsFinite(y) && x >= 0f && y >= 0f && x < width && y < height;

    internal static bool ValidScale(float mapScale, float drawScale) =>
        float.IsFinite(mapScale) && float.IsFinite(drawScale) && mapScale > 0f && drawScale > 0f;

    // Preserve original native behavior except inside our own local head-only capture.
    internal static bool CaptureScope(bool active, bool samePlayer, bool headOnly) =>
        active && samePlayer && headOnly;

    internal static bool SkipOverlaySelf(int index, int local, bool customEligible) =>
        index == local && !customEligible;

    // Native two-pixel step Manhattan outline, outer radius four / inner two.
    internal static bool IsOutlineOffset(int x, int y, int radius) =>
        (radius == 2 || radius == 4) && x >= -radius && x <= radius &&
        y >= -radius && y <= radius && x % 2 == 0 && y % 2 == 0 &&
        Math.Abs(x) + Math.Abs(y) == radius;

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
