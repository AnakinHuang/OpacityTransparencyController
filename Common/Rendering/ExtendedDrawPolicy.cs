namespace ProjectileEffectOpacity.Common.Rendering;

internal static class ExtendedDrawPolicy
{
    internal static float Scale(float original, int opacity) =>
        opacity == 100 ? original : opacity == 0 ? 0f : original * (opacity / 100f);
}
