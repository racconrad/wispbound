using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.VanillaBoss;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Common.Moon;

// Blood moon elites: one surface enemy in seven comes out tougher and bursts when it dies.
public class BloodTouched : GlobalNPC
{
	private const int Odds = 7, LateOdds = 4;

	private bool touched;

	public override bool InstancePerEntity => true;

	// The second half of the night: the moon is at its reddest and the elites come out of it more often.
	private static bool Late => Main.time > Main.nightLength / 2.0;

	private static bool Surface(float y) => y < Main.worldSurface * 16.0;

	private static bool Common(NPC npc) => !npc.friendly && !npc.townNPC && !npc.boss && npc.damage > 0 && npc.lifeMax > 5
		&& npc.aiStyle != NPCAIStyleID.Worm && !npc.SpawnedFromStatue && Surface(npc.position.Y);

	public override void OnSpawn(NPC npc, IEntitySource source) {
		if (!Main.bloodMoon || Main.dayTime || source is EntitySource_Parent || !Common(npc) || !Main.rand.NextBool(Late ? LateOdds : Odds)) return;
		Empower(npc);
		npc.life = npc.lifeMax;
		npc.netUpdate = true;
	}

	private void Empower(NPC npc) {
		touched = true;
		npc.lifeMax *= 2;
		npc.damage = (int)(npc.damage * 1.3f);
		npc.knockBackResist *= 0.5f;
		npc.value *= 3f;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(touched);

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) {
		if (!bitReader.ReadBit() || touched) return;
		bool full = npc.life >= npc.lifeMax;
		Empower(npc);
		if (full) npc.life = npc.lifeMax;
	}

	public override void PostAI(NPC npc) {
		if (!touched || Main.dedServ) return;
		Lighting.AddLight(npc.Center, 0.55f, 0.05f, 0.05f);
		if (!Main.rand.NextBool(3)) return;
		Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Blood, 0f, -2f, 0, default, 1.4f);
		dust.noGravity = true;
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (touched) drawColor = Color.Lerp(drawColor, new Color(255, 70, 70), 0.5f);
	}

	public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo) {
		if (touched) target.AddBuff(BuffID.Bleeding, 300);
	}

	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (!touched || npc.life > 0 || Main.dedServ) return;
		new RingParticle(npc.Center, new Color(255, 50, 50), 8f, 90f, 22).Emit();
		for (int i = 0; i < 24; i++)
			new SparkParticle(npc.Center, Main.rand.NextVector2Circular(7f, 7f), new Color(255, 60, 60), 1f, 30, 0.93f).Emit();
	}

	public override void OnKill(NPC npc) {
		if (!touched) return;
		const int Drops = 6;
		for (int i = 0; i < Drops; i++) {
			Vector2 dir = (i * MathHelper.TwoPi / Drops).ToRotationVector2();
			BossPatternNPC.Dart(npc, BossStyles.BloodDrop, npc.Center + dir * 20f, dir * 5f, 36, Main.hardMode ? 40 : 14);
		}
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!Main.bloodMoon || Main.dayTime || !Surface(player.position.Y)) return;
		spawnRate = (int)(spawnRate * (Late ? 0.5f : 0.65f));
		maxSpawns = (int)(maxSpawns * (Late ? 1.7f : 1.4f));
	}
}
