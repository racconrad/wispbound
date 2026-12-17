using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.Items.Moon;

// Opens the map and takes the wielder to any point of it. Not for escaping a boss.
public class WorldMirror : MoonCurio
{
	public override void SetDefaults() {
		Item.value = Item.sellPrice(gold: 2);
		base.SetDefaults();
		Item.rare = ItemRarityID.Red;
	}

	public override bool CanUseItem(Player player) =>
		player.GetModPlayer<WorldTravelPlayer>().Wait == 0 && !EventWorld.AnyBoss();

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) player.GetModPlayer<WorldTravelPlayer>().OpenMap();
		return true;
	}

	public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor,
		Color itemColor, Vector2 origin, float scale) {
		int wait = Main.LocalPlayer.GetModPlayer<WorldTravelPlayer>().Wait;
		if (wait > 0) Utils.DrawBorderString(spriteBatch, (wait / 60 + 1).ToString(), position, Color.White, 0.9f, 0.5f, 0.5f);
	}
}
