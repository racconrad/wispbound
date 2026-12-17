using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Critters;

// ai0: mood, ai1: ticks in it, ai2: item it is after, ai3: ticks before it may hug the plush again.
// The server decides; the lines over its head come from the shared timer, so every client shows them.
public partial class Raccoon
{
	private enum Mood : byte { Wander, Seek, Flee, Wash, Hug, PlayDead }

	private const float Sight = 480f;
	private const int WashTicks = 120, HugTicks = 180, DeadTicks = 100, BoredTicks = 1200, HugRest = 900;

	// Server only beyond the type, which clients need to draw it.
	private int held, heldStack, heldPrefix;

	private Mood State { get => (Mood)NPC.ai[0]; set => NPC.ai[0] = (float)value; }
	private ref float Timer => ref NPC.ai[1];
	private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

	public override void AI() {
		Timer++;
		if (NPC.ai[3] > 0f) NPC.ai[3]--;
		if (Server && NPC.justHit && State != Mood.PlayDead) Set(Mood.PlayDead);
		switch (State) {
			case Mood.Wander: Wander(); break;
			case Mood.Seek: Seek(); break;
			case Mood.Flee: Flee(); break;
			case Mood.Wash: Wash(); break;
			case Mood.Hug: Hug(); break;
			case Mood.PlayDead: PlayDead(); break;
		}
	}

	private void Wander() {
		if (Main.dayTime && Timer % 150 == 149) {
			ClockOut();
			return;
		}
		if (Timer % 240 == 120) Mock();
		if (Server && Timer % 150 == 0) {
			NPC.direction = Main.rand.NextBool() ? 1 : -1;
			NPC.netUpdate = true;
		}
		Walk(1f, NPC.direction);
		if (!Server || Timer % 30 != 0) return;
		int found = Find();
		if (found < 0) return;
		NPC.ai[2] = found;
		Set(Mood.Seek);
	}

	private void Seek() {
		Item item = Main.item[(int)NPC.ai[2]];
		if (!Wanted(item)) {
			if (Server) Set(Mood.Wander);
			return;
		}
		Walk(2.6f, item.Center.X > NPC.Center.X ? 1 : -1);
		if (!Server || !NPC.Hitbox.Intersects(item.Hitbox)) return;
		if (item.type == ItemID.SpiffoPlush) Set(Mood.Hug);
		else Grab(item, (int)NPC.ai[2]);
	}

	private void Flee() {
		if (Timer == 1) Say("Steal");
		Player chaser = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
		Walk(3.6f, chaser.Center.X < NPC.Center.X ? 1 : -1);
		// Raccoons wash their food; this one washes it away.
		if (Server && NPC.wet && ItemID.Sets.IsFood[held]) Set(Mood.Wash);
		else if (Timer == BoredTicks - 1) Say("Bored");
		else if (Server && Timer >= BoredTicks) {
			DropHeld();
			Set(Mood.Wander);
		}
	}

	private void Wash() {
		NPC.velocity.X *= 0.8f;
		if (Timer == 1) Say("Wash");
		if (!Main.dedServ && Timer % 6 == 0)
			Dust.NewDustDirect(NPC.position, NPC.width, NPC.height / 2, DustID.Water, 0f, -1.5f).noGravity = true;
		if (Timer == WashTicks - 1) Say("Gone");
		if (!Server || Timer < WashTicks) return;
		held = 0;
		Set(Mood.Wander);
	}

	private void Hug() {
		NPC.velocity.X *= 0.8f;
		if (Timer == 1) Say("Hug");
		if (!Main.dedServ && Timer % 20 == 0)
			Dust.NewDustPerfect(NPC.Top, DustID.PinkTorch, new Vector2(0f, -1.2f), 0, default, 1.2f).noGravity = true;
		if (Timer == HugTicks - 1) Say("Gift");
		if (!Server || Timer < HugTicks) return;
		Item.NewItem(NPC.GetSource_FromAI(), NPC.Hitbox, Main.rand.Next(Gifts));
		NPC.ai[3] = HugRest;
		Set(Mood.Wander);
	}

	private void PlayDead() {
		NPC.velocity.X *= 0.85f;
		if (Timer == 1) Say("Dead");
		if (Server && Timer >= DeadTicks) Set(held > 0 ? Mood.Flee : Mood.Wander);
	}

	// Nocturnal and unionised: at dawn it ends its shift and vanishes in a puff.
	private void ClockOut() {
		Say("Dawn");
		if (!Main.dedServ)
			for (int i = 0; i < 12; i++) Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke);
		if (!Server) return;
		NPC.active = false;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
	}

	// A wild raccoon has opinions about the tame ones.
	private void Mock() {
		int pet = ModContent.ProjectileType<Projectiles.Pets.RaccoonPet>(), shiny = ModContent.ProjectileType<Projectiles.Pets.PrismaticRaccoonPet>();
		foreach (Projectile p in Main.ActiveProjectiles) {
			if (p.Distance(NPC.Center) > Sight) continue;
			if (p.type == pet) Say("Traitor");
			else if (p.type == shiny) Say("Show");
			else continue;
			return;
		}
	}

	// Frames: 0 idle, 1-4 walk, 5 on its back.
	public override void FindFrame(int frameHeight) {
		int frame;
		if (State == Mood.PlayDead && Timer < DeadTicks) frame = 5;
		else if (System.Math.Abs(NPC.velocity.X) < 0.3f) frame = 0;
		else {
			NPC.frameCounter += System.Math.Abs(NPC.velocity.X) * 0.25f;
			frame = 1 + (int)(NPC.frameCounter / 2f) % 4;
		}
		NPC.frame.Y = frame * frameHeight;
	}

	private void Walk(float speed, int dir) {
		NPC.direction = NPC.spriteDirection = dir;
		NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, dir * speed, 0.1f);
		if (NPC.collideX && NPC.velocity.Y == 0f) NPC.velocity.Y = -6f;
		Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
	}

	// The nearest thing lying loose on dry ground; the plush first, unless it was just hugged.
	private int Find() {
		int best = -1;
		float bestDistance = Sight;
		for (int i = 0; i < Main.maxItems; i++) {
			Item item = Main.item[i];
			if (!Wanted(item) || item.type == ItemID.SpiffoPlush && NPC.ai[3] > 0f) continue;
			float distance = item.Distance(NPC.Center) - (item.type == ItemID.SpiffoPlush ? Sight : 0f);
			if (distance < bestDistance) (best, bestDistance) = (i, distance);
		}
		return best;
	}

	// Water is left alone, so a moon offering or a wishing well keeps its stars.
	private bool Wanted(Item item) => item.active && !item.IsAir && !item.wet && item.noGrabDelay == 0
		&& item.Distance(NPC.Center) < Sight;

	private void Grab(Item item, int index) {
		(held, heldStack, heldPrefix) = (item.type, item.stack, item.prefix);
		item.TurnToAir();
		item.active = false;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncItem, -1, -1, null, index);
		Set(Mood.Flee);
	}

	private void DropHeld() {
		if (held <= 0) return;
		Item.NewItem(NPC.GetSource_FromAI(), NPC.Hitbox, held, heldStack, prefixGiven: heldPrefix);
		held = 0;
		NPC.netUpdate = true;
	}

	private void Set(Mood next) {
		State = next;
		Timer = 0;
		NPC.netUpdate = true;
	}

	private void Say(string key) {
		if (Main.dedServ) return;
		CombatText.NewText(NPC.Hitbox, new Color(230, 220, 200), Language.GetTextValue("Mods.Wispbound.Raccoon." + key));
	}
}
