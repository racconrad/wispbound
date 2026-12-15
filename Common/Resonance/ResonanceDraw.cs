using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs;

namespace Wispbound.Common.Resonance
{
	public class ResonanceDraw : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public override void SetBestiary(NPC npc, BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			if (npc.boss) {
				bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Resonance.BestiaryBossHint"));
			}
		}

		public override void PostAI(NPC npc) {
			if (Main.netMode == NetmodeID.Server) return;
			if (npc.realLife >= 0 && npc.realLife != npc.whoAmI) return;

			ResonanceGlobalNPC state = npc.GetGlobalNPC<ResonanceGlobalNPC>();
			for (int i = 0; i < ResonanceGlobalNPC.MaxSlots; i++)
				if (state.slotTicks[i] > 0 && state.slotMarks[i] != Mark.None)
					if (Main.rand.NextFloat() < ResonanceTier.Effects(state.tier))
						MarkParticles.Tick(npc, state.slotMarks[i], state.slotTicks[i]);

			if (npc.HasBuff(ModContent.BuffType<RotDebuff>()) && Main.rand.NextBool(4)) {
				Color rotColor = ReactionCatalog.ColorFor(ReactionId.Rot);
				Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Shadowflame, 0f, -0.8f, 0, rotColor, 0.8f);
				d.noGravity = true;
			}
		}

		internal static Texture2D LoadExtra(int id) {
			Asset<Texture2D> asset = TextureAssets.Extra[id];
			if (!asset.IsLoaded) Main.Assets.Request<Texture2D>($"Images/Extra_{id}", AssetRequestMode.ImmediateLoad);
			return asset.IsLoaded ? asset.Value : null;
		}
	}
}
