using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameInput;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.Config.UI;
using Terraria.UI;

namespace ProjectileEffectOpacity.Common.UI;

/// <summary>
/// A single native integer percentage setting with a text/step row above a native slider.
/// Both rows bind the same pending member; no proxy fields or config copies.
/// </summary>
public sealed class OpacityAdjustmentElement : ConfigElement
{
    public override void OnBind()
    {
        base.OnBind();
        Height.Set(66f, 0f);

        int min = RangeAttribute?.Min is int minValue ? minValue : 0;
        int max = RangeAttribute?.Max is int maxValue ? maxValue : 200;
        int Read() => Math.Clamp((int)GetObject(), min, max);
        void Write(int value)
        {
            int normalized = Math.Clamp(value, min, max);
            if ((int)GetObject() != normalized)
                SetObject(normalized);
        }

        var inputPanel = new UIPanel();
        inputPanel.SetPadding(0f);
        inputPanel.Left.Set(-116f, 1f);
        inputPanel.Top.Set(2f, 0f);
        inputPanel.Width.Set(72f, 0f);
        inputPanel.Height.Set(28f, 0f);
        Append(inputPanel);

        var input = new PercentAdjustmentInput(Read, Write);
        input.Left.Set(5f, 0f);
        input.Top.Set(4f, 0f);
        input.Width.Set(-10f, 1f);
        input.Height.Set(21f, 0f);
        inputPanel.Append(input);

        AddStepButton("-", -1, -42f);
        AddStepButton("+", 1, -21f);

        void AddStepButton(string label, int delta, float left)
        {
            var button = new StepButton(label == "+");
            button.SetPadding(0f);
            button.Left.Set(left, 1f);
            button.Top.Set(2f, 0f);
            button.Width.Set(19f, 0f);
            button.Height.Set(28f, 0f);
            button.OnLeftClick += (_, _) =>
            {
                input.Commit();
                Write(Read() + delta);
                input.Refresh();
            };
            Append(button);
        }

        // Bind the real native integer range element to the very same pending
        // member, not to a mirror property. Its native drag/tooltip logic
        // and SetObject -> SetPendingChanges pipeline remain intact.
        var slider = new AdjustmentSlider();
        slider.Bind(MemberInfo, Item, List, Index);
        slider.OnBind();
        slider.Top.Set(34f, 0f);
        slider.Height.Set(30f, 0f);
        slider.Width.Set(0f, 1f);
        Append(slider);
    }

    // tML's IntRangeElement is internal. The public primitive base
    // provides the native range UI; use its integer proportion contract.
    private sealed class AdjustmentSlider : PrimitiveRangeElement<int>
    {
        public override void OnBind()
        {
            base.OnBind();
            DrawLabel = false;
        }

        public override int NumberTicks => (Max - Min) / Increment + 1;
        public override float TickIncrement => (float)Increment / (Max - Min);
        protected override float Proportion
        {
            get => (GetValue() - Min) / (float)(Max - Min);
            set => SetValue(Min + (int)Math.Round(value * (Max - Min) / Increment) * Increment);
        }

        protected override int GetValue() => Math.Clamp(base.GetValue(), Min, Max);
        protected override void SetValue(object value)
        {
            if (value is int number)
            {
                int normalized = Math.Clamp(number, Min, Max);
                if ((int)GetObject() != normalized) base.SetValue(normalized);
            }
        }
    }
}

// tML's UIFocusInputTextField is internal. Use the same public Terraria
// text-input pipeline instead of reflecting private UI or duplicating data.
internal sealed class PercentAdjustmentInput : UIElement
{
    private readonly Func<int> getValue;
    private readonly Action<int> setValue;
    private string text;
    private bool focused;
    private int blinkCounter;

    internal PercentAdjustmentInput(Func<int> getValue, Action<int> setValue)
    {
        this.getValue = getValue;
        this.setValue = setValue;
        Refresh();
    }

    internal void Refresh() => text = getValue().ToString(CultureInfo.InvariantCulture);

    public override void LeftClick(UIMouseEvent evt)
    {
        base.LeftClick(evt);
        if (focused || (Main.CurrentInputTextTakerOverride != null &&
            !ReferenceEquals(Main.CurrentInputTextTakerOverride, this)))
            return;

        Main.CurrentInputTextTakerOverride = this;
        Main.clrInput();
        Main.inputTextEnter = false;
        Main.inputTextEscape = false;
        focused = true;
        blinkCounter = 0;
        Refresh();
    }

    public override void Update(GameTime gameTime)
    {
        if (focused && (!Main.hasFocus || !ReferenceEquals(Main.CurrentInputTextTakerOverride, this)))
            Cancel();

        if (focused && Main.mouseLeft &&
            !ContainsPoint(new Vector2(Main.mouseX, Main.mouseY)))
            Commit();

        if (!focused)
            Refresh();

        base.Update(gameTime);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        if (focused)
        {
            PlayerInput.WritingText = true;
            Main.instance.HandleIME();
            text = Main.GetInputText(text);
            if (Main.inputTextEscape)
            {
                Main.inputTextEscape = false;
                Cancel();
            }
            else if (Main.inputTextEnter)
            {
                Main.inputTextEnter = false;
                Commit();
            }
            blinkCounter++;
        }
        else
        {
            // The native slider may have changed the pending value in this
            // draw/update cycle. Do not display a stale cached number.
            Refresh();
        }

        string display = text;
        // Keep long invalid drafts from drawing outside the small input box.
        if (display.Length > 6)
            display = display.Substring(display.Length - 6);
        if (focused && (blinkCounter / 20) % 2 == 0)
            display += "|";
        CalculatedStyle dimensions = GetDimensions();
        Utils.DrawBorderString(spriteBatch, display,
            new Vector2(dimensions.X, dimensions.Y), Color.White, 0.85f);
    }

    private void ReleaseFocus()
    {
        focused = false;
        if (ReferenceEquals(Main.CurrentInputTextTakerOverride, this))
            Main.CurrentInputTextTakerOverride = null;
    }

    private void Cancel()
    {
        ReleaseFocus();
        Refresh();
    }

    public override void OnDeactivate()
    {
        Cancel();
        base.OnDeactivate();
    }

    internal void Commit()
    {
        if (!focused)
            return;

        ReleaseFocus();
        if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ||
             int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
            setValue(value);
        Refresh();
    }
}
