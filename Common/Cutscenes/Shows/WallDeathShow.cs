using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// Follows the Wall's own death: each section bursts in turn, then the mouth, and everything it held climbs out,
// the souls of light and of dark.
internal sealed class WallDeathShow(int wall) : CutsceneShow
{
	private const int Release = WallDying.Death, End = Release + 220;
	private static readonly Color Fire = new(255, 120, 40), Meat = new(200, 40, 60);
	private static readonly Color[] Light = { new(255, 235, 170), new(180, 235, 255) };
	private static readonly Color[] Dark = { new(170, 70, 230), new(100, 40, 160) };

	private int time;
	private bool lost;

	public override bool Done => lost || time > End;

	public override float Gloom => Ramp(time, 0, 60) * (1f - Ramp(time, End - 90, End));

	public override void Update() {
		if (WallDying.Current(out NPC npc, out int age) && npc.whoAmI == wall) (At, time) = (npc.Center, age);
		// Gone before its time, it was not a death.
		else if (time < WallDying.Death - 5) { lost = true; return; }
		else time++;
		for (int section = WallDying.Sections; section >= 0; section--) {
			int when = WallDying.Time(section);
			if (time == when) Burst(section);
			else if (time >= when - WallDying.Beat && time < when && time % 6 == 0) Crumble(section);
		}
		if (time == Release) Open();
		if (time > Release && time < End - 60) Souls();
		Lighting.AddLight(At, 1f, 0.6f, 0.5f);
	}

	private Vector2 Spot(int section, int side) =>
		At + new Vector2(Main.rand.NextFloat(-70f, 70f), side * section * WallDying.Section + Main.rand.NextFloat(-50f, 50f));

	private void Crumble(int section) {
		for (int side = -1; side <= 1; side += 2) {
			Vector2 at = Spot(section, side);
			Explode(at, 0.45f);
			for (int i = 0; i < 6; i++)
				Dust.NewDust(at - new Vector2(20f), 40, 40, DustID.Blood, Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-6f, 2f), 0, default, 2f);
		}
		if (time % 12 == 0) SoundEngine.PlaySound(SoundID.NPCHit8 with { Pitch = -0.4f, Volume = 0.7f }, Main.LocalPlayer.Center);
	}

	// The outermost section stands for all the wall beyond it.
	private void Burst(int section) {
		int far = section == WallDying.Sections ? section + 5 : section;
		for (int step = section; step <= far; step++)
			for (int side = -1; side <= 1; side += 2) {
				if (step == 0 && side > 0) continue;
				Vector2 at = Spot(step, side);
				Explode(at, step == 0 ? 2.2f : 1f);
				Chunks(NPCID.WallofFlesh, at);
			}
		VfxShake.At(At, section == 0 ? 18f : 7f, 0.2f, 3000f);
		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.7f + section * 0.08f }, Main.LocalPlayer.Center);
		if (section == 0) SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -0.6f }, At);
	}

	private static void Explode(Vector2 at, float size) {
		new GlowParticle(at, Vector2.Zero, Color.White, 1.6f * size, 10).Emit();
		new GlowParticle(at, Vector2.Zero, Fire, 2.6f * size, 22).Emit();
		new RingParticle(at, Meat, 10f, 170f * size, 26).Emit();
		for (int i = 0; i < (int)(18 * size); i++)
			new ShardParticle(at, Main.rand.NextVector2Circular(10f, 10f) * size, i % 2 == 0 ? Meat : Fire,
				Main.rand.NextFloat(0.8f, 1.4f), 60, 0.96f, 0.24f).Emit();
		for (int i = 0; i < 4; i++)
			new SmokeParticle(at, Main.rand.NextVector2Circular(3f, 3f), new Color(60, 12, 16), 0.7f, 2.6f, 55, 0.93f, -0.03f).Emit();
	}

	private void Open() {
		for (int i = 0; i < 8; i++) {
			Vector2 at = At + Main.rand.NextVector2Circular(90f, 200f);
			Explode(at, 1.6f);
			Chunks(NPCID.WallofFlesh, at);
		}
		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.8f }, At);
		SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.6f }, At);
		VfxShake.At(At, 20f, 0.1f, 3200f);
		new GlowParticle(At, Vector2.Zero, Color.White, 8f, 36).Emit();
		for (int i = 0; i < 6; i++) new RingParticle(At, i % 2 == 0 ? Light[0] : Dark[0], 20f, 240f + i * 190f, 34 + i * 7).Emit();
		ColumnParticle.Spawn(At, Light[0], 90f, 170, -0.06f);
		ColumnParticle.Spawn(At, Dark[0], 90f, 170, 0.06f);
	}

	// One of light and one of dark at a time, winding opposite ways as they rise.
	private void Souls() {
		for (int kind = 0; kind < 2; kind++) {
			Color color = (kind == 0 ? Light : Dark)[Main.rand.Next(2)];
			float side = kind == 0 ? -1f : 1f;
			Vector2 from = At + new Vector2(Main.rand.NextFloat(-80f, 80f), Main.rand.NextFloat(-500f, 500f));
			Vector2 way = new(side * Main.rand.NextFloat(1f, 5f), -Main.rand.NextFloat(3f, 9f));
			new RibbonParticle(from, way, color, 14f, 70, side * Main.rand.NextFloat(0.02f, 0.07f)).Emit();
			new SparkParticle(from, way, color, 1.4f, 60, 0.99f).Emit();
			if (time % 8 == 0) new GlowParticle(from, way * 0.6f, color, 0.8f, 50, 0.98f).Emit();
		}
		if (time % 20 == 0) SoundEngine.PlaySound(SoundID.NPCDeath6 with { Pitch = Main.rand.NextFloat(-0.4f, 0.4f), Volume = 0.4f }, At);
	}
}
