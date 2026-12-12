using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader.Config.UI;
using Terraria.UI;
using ProjectileEffectOpacity.Common.Rendering;

namespace ProjectileEffectOpacity.Common.UI;

// Native config element; fixed-height paged selector, no custom text focus.
public sealed class PlayerLayerPicker : ConfigElement<string>
{
    private const int PageSize = 5;
    private string[] choices = Array.Empty<string>();
    private int page;
    private UITextPanel<string>[] rows;
    private UITextPanel<string> current, pageLabel;
    private static string L(string key) => Language.GetTextValue("Mods.ProjectileEffectOpacity.LayerPicker." + key);

    public override void OnBind()
    {
        base.OnBind();
        DrawLabel = false;
        Height.Set(212f, 0f);
        choices = PlayerLayerControl.AvailableIds();
        int selected = Array.IndexOf(choices, Value);
        page = selected < 0 ? 0 : selected / PageSize;
        current = Button("", 4, 0f, 1f, () => { });
        current.IgnoresMouseInteraction = true;
        rows = new UITextPanel<string>[PageSize];
        for (int i = 0; i < rows.Length; i++)
        {
            int index = i;
            rows[i] = Button("", 35 + i * 28, 0f, 1f, () =>
            {
                int choice = page * PageSize + index;
                if (MemberInfo.CanWrite && choice < choices.Length)
                {
                    Value = choices[choice];
                    Refresh();
                }
            });
        }
        Button("<", 178, 0f, .18f, () => { if (page > 0) { page--; Refresh(); } });
        pageLabel = Button("", 178, .18f, .64f, () => { });
        pageLabel.IgnoresMouseInteraction = true;
        Button(">", 178, .82f, .18f, () => { if ((page + 1) * PageSize < choices.Length) { page++; Refresh(); } });
        Refresh();
    }

    private UITextPanel<string> Button(string text, int top, float left, float width, Action action)
    {
        var button = new UITextPanel<string>(text, .68f);
        button.Left.Set(2, left);
        button.Width.Set(-4, width);
        button.Top.Set(top, 0);
        button.Height.Set(26, 0);
        button.SetPadding(0);
        button.BackgroundColor = new Color(57, 45, 80, 216);
        button.OnLeftClick += (_, _) => action();
        Append(button);
        return button;
    }

    private void Refresh()
    {
        current.SetText(L("Selected") + ": " + (string.IsNullOrEmpty(Value) ? L("None") : Value));
        for (int i = 0; i < rows.Length; i++)
        {
            int index = page * PageSize + i;
            bool valid = index < choices.Length;
            rows[i].SetText(valid ? choices[index] : "");
            rows[i].IgnoresMouseInteraction = !valid || !MemberInfo.CanWrite;
            rows[i].BackgroundColor = valid && choices[index] == Value ? new Color(81, 116, 85) : new Color(57, 45, 80, 216);
        }
        pageLabel.SetText((page + 1) + " / " + Math.Max(1, (choices.Length + PageSize - 1) / PageSize));
    }
}
