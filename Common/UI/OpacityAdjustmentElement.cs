using AnakinsQoL.Internal;
using Terraria.UI;

namespace ProjectileEffectOpacity.Common.UI;

// Preserve the public editor identity used by existing LMC Scalar V1 registrations.
public sealed class OpacityAdjustmentElement : NativeIntegerPrecisionElement
{
    protected override UIElement CreateStepButton(bool plus) => new StepButton(plus);
}
