using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.States;
using Terraria.Localization;
using Terraria.ModLoader.Config.UI;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace ProjectileEffectOpacity.Common.UI;

// The stock enum panel budgets four buttons per row even when a nested list
// fits only three. Use the same column count for placement and height.
public sealed class RuleChoiceElement : ConfigElement
{
    private const int Columns = 3, Header = 30, Row = 26;
    private UIAutoScaleTextTextPanel<string> current;
    private UIElement grid;
    private object selected;
    private string prefix;
    private string hoverHint;

    public override void OnBind()
    {
        base.OnBind();
        prefix = "Mods.ProjectileEffectOpacity.Configs." + MemberInfo.Type.Name + ".";
        current = Button(2, 0.42f, 0.58f, Toggle);
        Append(current);
        var hint = TooltipFunction;
        TooltipFunction = () => hoverHint ?? (current.IsMouseHovering
            ? Language.GetTextValue(prefix + selected + ".Tooltip") : hint?.Invoke());
        Refresh();
    }

    private static UIAutoScaleTextTextPanel<string> Button(int top, float left, float width, Action click)
    {
        var button = new UIAutoScaleTextTextPanel<string>("", .77f);
        button.SetPadding(2f);
        button.Top.Set(top, 0);
        button.Left.Set(2, left);
        button.Width.Set(-4, width);
        button.Height.Set(Row - 2, 0);
        button.OnLeftClick += (_, _) => click();
        return button;
    }

    private void Refresh()
    {
        selected = GetObject();
        string label = Enum.IsDefined(MemberInfo.Type, selected)
            ? Language.GetTextValue(prefix + selected + ".Label") : "-";
        current.SetText(label + (grid == null ? "  +" : "  -"));
    }

    private void Toggle()
    {
        if (!MemberInfo.CanWrite) return;
        int height = Header;
        if (grid == null)
        {
            var values = Enum.GetValues(MemberInfo.Type);
            int rows = (values.Length + Columns - 1) / Columns;
            grid = new UIElement();
            grid.Top.Set(Header, 0);
            grid.Width.Set(0, 1);
            grid.Height.Set(rows * Row, 0);
            int i = 0;
            foreach (object value in values)
            {
                var button = Button(i / Columns * Row, (i % Columns) / (float)Columns, 1f / Columns, () =>
                {
                    SetObject(value);
                    Toggle();
                });
                button.SetText(Language.GetTextValue(prefix + value + ".Label"));
                button.OnMouseOver += (_, _) => hoverHint = Language.GetTextValue(prefix + value + ".Tooltip");
                button.OnMouseOut += (_, _) => hoverHint = null;
                if (Equals(value, selected))
                    button.BackgroundColor = new Color(81, 116, 85);
                grid.Append(button);
                i++;
            }
            Append(grid);
            height += rows * Row;
        }
        else
        {
            grid.Remove();
            grid = null;
        }
        hoverHint = null;
        Height.Set(height, 0);
        if (Parent is UISortableElement wrapper)
            wrapper.Height.Set(height, 0);
        Refresh();
        Parent?.Recalculate();
    }
}
