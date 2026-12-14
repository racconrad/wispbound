using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// One independent piece of the granite armour. ai[0] holds the chest's NPC index; the chest runs the dance clock.
public abstract partial class SovereignPiece : ModNPC
{
	private const int TrailLength = 8;

	internal abstract PieceKind Kind { get; }
	protected abstract int BaseLife { get; }
	protected abstract Point Size { get; }
	protected abstract Vector2 Anchor { get; }
	protected abstract int GoreType { get; }
	// Where the piece starts while it is still unformed, relative to its slot, and how it turns as it forms.
	protected abstract Vector2 FormFrom { get; }
	protected virtual float FormSpin => 0f;
	// Fast pieces leave a dark echo behind and a shadow on the floor.
	protected virtual bool Shadowed => false;

	protected Vector2 goal;
	protected float follow = 0.1f;
	protected float smooth = 0.2f;
	protected float drawRot;
	protected float pop;
	protected bool strike;
	protected Vector2 vel;
	private float formAlpha;
	private float flash;
	private int lastState = -1;
	private float floorY;
	private int tick;
	protected int Tick => tick;
	private readonly Vector2[] trail = new Vector2[TrailLength];

	public override string Texture => "Wispbound/Content/NPCs/Abyss/Sovereign/" + Name;

	protected virtual string ArtPath => Texture;

	internal int ScrapType => GoreType;

	internal HollowSovereign Master {
		get {
			int i = (int)NPC.ai[0];
			return i >= 0 && i < Main.maxNPCs && Main.npc[i].active && Main.npc[i].ModNPC is HollowSovereign m ? m : null;
		}
	}

	protected int State => SovereignRules.DamageState(NPC.life, NPC.lifeMax);

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 1;
		NPCID.Sets.DontDoHardmodeScaling[Type] = true;
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
	}

	public override void SetDefaults() {
		NPC.width = Size.X;
		NPC.height = Size.Y;
		NPC.lifeMax = BaseLife;
		NPC.damage = 44;
		NPC.defense = 12;
		NPC.knockBackResist = 0f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.npcSlots = 0f;
		NPC.dontCountMe = true;
		NPC.value = 0f;
		NPC.HitSound = SoundID.NPCHit4;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
		NPC.lifeMax = (int)(NPC.lifeMax * 0.65f * bossAdjustment * balance);
		NPC.damage = (int)(NPC.damage * 0.7f);
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
		cooldownSlot = ImmunityCooldownID.Bosses;
		return strike;
	}

	public override void AI() {
		HollowSovereign master = Master;
		if (master == null) {
			NPC.active = false;
			return;
		}
		NPC.target = master.NPC.target;
		tick++;
		if (Shadowed && tick % 6 == 0)
			floorY = SovereignWorld.FloorY(NPC.Center, 40);
		if (master.Assembling) {
			Form(master);
			return;
		}
		if (Spent && Falls) {
			Lie();
			return;
		}
		NPC.dontTakeDamage = Spent;
		NPC.localAI[0] = 1f;
		formAlpha = 1f;
		strike = false;
		smooth = 0.2f;
		pop *= 0.9f;
		flash *= 0.88f;
		Perform(master, master.TargetPlayer);
		if (lastState >= 0 && State > lastState)
			Cracked(master);
		lastState = State;
		// Velocity chases the goal instead of snapping to it: moves start soft and end soft.
		vel = Vector2.Lerp(vel, (goal - NPC.Center) * follow, smooth);
		NPC.Center += vel;
		if (tick % 2 == 0) {
			Array.Copy(trail, 0, trail, 1, TrailLength - 1);
			trail[0] = NPC.Center;
		}
		Lighting.AddLight(NPC.Center, 0.1f, 0.35f, 0.45f);
		if (Shadowed || vel.LengthSquared() > 36f)
			Wake();
	}

	// Fast pieces shed soft light and sparks along their path.
	private void Wake() {
		float speed = vel.Length();
		if (Main.dedServ || speed < 5f || tick % 2 != 0 || !VfxArt.Visible(NPC.Center, 200f))
			return;
		Vector2 at = NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.35f, NPC.height * 0.35f);
		new GlowParticle(at, -vel * 0.05f, SovereignFx.Cyan, 0.9f, 22).Emit();
		if (speed > 9f)
			new SparkParticle(at, -vel * 0.1f + Main.rand.NextVector2Circular(1f, 1f), SovereignFx.Pale, 0.7f, 16, 0.92f).Emit();
	}

	protected virtual void Perform(HollowSovereign master, Player player) => Idle(master);

	protected Vector2 Rest(HollowSovereign master) {
		float t = Main.GameUpdateCount;
		float k = (int)Kind;
		// Each piece hops on its own beat and drifts a little toward the player.
		Player player = master.TargetPlayer;
		float drift = player == null ? 0f : Math.Clamp((player.Center.X - master.NPC.Center.X) * 0.02f, -14f, 14f);
		return master.NPC.Center + Anchor.RotatedBy(master.Tilt)
			+ new Vector2(8f * MathF.Sin(t * 0.021f + k * 2.1f) + drift, -10f * MathF.Abs(MathF.Sin(t * 0.045f + k * 1.1f)));
	}

	protected void Idle(HollowSovereign master, float speed = 0.1f) {
		goal = Rest(master);
		follow = speed;
		drawRot = Utils.AngleLerp(drawRot, master.Tilt + 0.05f * MathF.Sin(Main.GameUpdateCount * 0.03f + (int)Kind * 1.7f), 0.1f);
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ)
			return;
		if (NPC.life > 0) {
			// The piece flinches away from the blow, flashes, and shakes the chest it hangs from.
			vel.X += hit.HitDirection * MathF.Min(7f, 2f + hit.Damage * 0.04f);
			drawRot += hit.HitDirection * 0.1f;
			flash = 1f;
			Master?.Recoil(new Vector2(hit.HitDirection * 1.4f, 0f));
			SovereignSignature.Burst(Kind, NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.3f, NPC.height * 0.3f), 0.5f);
			return;
		}
		Master?.Recoil(new Vector2(hit.HitDirection * 4f, -3f));
		// Breaking: the piece's shadow lifts off it and dissolves.
		BossAudio.Play(BossAudio.SovereignBreak, NPC.Center);
		SovereignShade.Release(NPC.Center, ArtPath, drawRot, NPC.width, NPC.height);
		SovereignSignature.Burst(Kind, NPC.Center, 2.2f);
	}
}
