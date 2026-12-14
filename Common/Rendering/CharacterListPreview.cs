using System;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// UICharacter uses a serialized clone and sets Main.CurrentPlayer only inside
// its native calls. Never use Main.LocalPlayer or the list's original save.
[Autoload(Side = ModSide.Client)]
public sealed class CharacterListPreview : ModSystem
{
    [ThreadStatic] private static bool inRow;

    internal static bool Matches(Player player) =>
        inRow && Main.gameMenu && !Main.dedServ && player != null &&
        ReferenceEquals(player, Main.CurrentPlayer);

    internal static bool SkipMenuDraw(ref Terraria.DataStructures.PlayerDrawSet info) =>
        Main.gameMenu && (info.headOnlyRender || !Matches(info.drawPlayer));

    public override void Load()
    {
        On_UICharacter.DrawSelf += Draw;
    }

    public override void Unload()
    {
        On_UICharacter.DrawSelf -= Draw;
        inRow = false;
    }

    private static void Draw(On_UICharacter.orig_DrawSelf orig, UICharacter self, SpriteBatch batch)
    {
        bool previous = inRow;
        inRow = self.Parent is UICharacterListItem;
        try { orig(self, batch); }
        finally { inRow = previous; }
    }
}
