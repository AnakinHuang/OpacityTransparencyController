using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using Terraria.ModLoader;
using ProjectileEffectOpacity.Common.Diagnostics;

namespace ProjectileEffectOpacity.Common.UI;

internal sealed class OpacityStatisticsRow : UIElement
{
    private readonly UIText name = new("", 1f) { IgnoresMouseInteraction = true };
    private readonly UIText value = new("", 1f) { IgnoresMouseInteraction = true, TextColor = new Color(189, 163, 245) };
    private string label = "", formatted = "", tip = "";
    private float lastWidth = -1;

    internal OpacityStatisticsRow()
    {
        Width.Set(0, 1);
        Height.Set(54, 0);
        value.Top.Set(27, 0);
        Append(name);
        Append(value);
    }

    internal void SetRow(string[] row)
    {
        if (label == row[2] && formatted == row[3] && tip == row[4]) return;
        label = row[2]; formatted = row[3]; tip = row[4];
        RefreshText();
    }

    private void RefreshText()
    {
        lastWidth = GetInnerDimensions().Width;
        float width = Math.Max(1, lastWidth);
        float Measure(string text) => FontAssets.MouseText.Value.MeasureString(text).X;
        name.SetText(OpacityStatisticsPolicy.FitText(label, width, Measure));
        value.SetText(OpacityStatisticsPolicy.FitText(formatted, width, Measure));
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (lastWidth != GetInnerDimensions().Width) RefreshText();
    }

    private static string Plain(string text) => text.Replace('[', '［').Replace(']', '］');

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        if (IsMouseHovering) HudTooltipText.ShowWithHeadings("[c/E3C989:" + Plain(label) + "]\n" + Plain(formatted) + (string.IsNullOrEmpty(tip) ? "" : "\n" + Plain(tip)), "", "[c/E3C989:" + OpacityStatistics.L("SourceMod") + "] " + ModContent.GetInstance<ProjectileEffectOpacity>().DisplayName);
    }
}
