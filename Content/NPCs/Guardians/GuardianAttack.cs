using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Guardians;

public enum AttackKind
{
	Leaf, Whirl, Seed, Jelly, Bubble, Frost, WaterSerpent, SandSerpent, Ember, Devil, Mirage,
	HolySerpent, LightFeather, LightMote, ReturnSpark, Steam, LightOrb
}

// Whoever commands attacks: they vanish once it stops fighting.
public interface IGuardianCaster
{
	bool IsFighting { get; }
}

// A living piece of a guardian's magic. It is an NPC so the player can strike it apart.
// ai[0] kind; ai[1] the guardian or the previous serpent segment; ai[2] variant; ai[3] state.
public partial class GuardianAttack : ModNPC
{
	private AttackKind Kind => (AttackKind)(int)NPC.ai[0];
	private int Age => (int)NPC.localAI[0];

	// Special guardians reuse the others' attack kinds, painted in their own element.
	private GuardianElement casterElement;

	private GuardianElement Element => casterElement ?? Kind switch {
		AttackKind.Leaf or AttackKind.Whirl or AttackKind.Seed => GuardianElement.Forest,
		AttackKind.Jelly or AttackKind.Bubble or AttackKind.Frost or AttackKind.WaterSerpent or AttackKind.Steam => GuardianElement.Ocean,
		AttackKind.SandSerpent or AttackKind.Ember or AttackKind.Devil or AttackKind.Mirage => GuardianElement.Desert,
		_ => GuardianElement.Holy
	};

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() {
		NPCID.Sets.ProjectileNPC[Type] = true;
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
	}

	public override void SetDefaults() {
		NPC.width = NPC.height = 20;
		NPC.lifeMax = 10;
		NPC.damage = 30;
		NPC.knockBackResist = 0.9f;
		NPC.aiStyle = -1;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.npcSlots = 0f;
		NPC.lavaImmune = true;
		NPC.value = 0f;
		NPC.HitSound = SoundID.Grass;
		NPC.DeathSound = SoundID.Item54;
	}

	// Size, toughness and lifetime depend on the kind, which is only known after spawning.
	private void Setup() {
		(int size, int toughness, bool breakable) = Kind switch {
			AttackKind.Leaf => (16, 1, true),
			AttackKind.Seed => (18, 4, true),
			AttackKind.Jelly => (26, 2, true),
			AttackKind.Bubble => (30, 1, true),
			AttackKind.Ember => (16, 1, true),
			AttackKind.Mirage => (34, 4, true),
			AttackKind.Whirl or AttackKind.Devil => (44, 1, false),
			AttackKind.Frost => (30, 1, false),
			AttackKind.LightFeather => (18, 1, true),
			AttackKind.LightMote => (26, 2, true),
			AttackKind.Steam => (70, 1, false),
			AttackKind.LightOrb => (30, 2, true),
			AttackKind.ReturnSpark => (26, 1, false),
			_ => (22, 1, false)
		};
		Vector2 center = NPC.Center;
		NPC.width = NPC.height = size;
		NPC.Center = center;
		NPC.life = NPC.lifeMax *= toughness;
		NPC.dontTakeDamage = !breakable;
		ModNPC caster = Caster();
		fromThreshold = caster is ThresholdGuardian;
		if (caster is SpecialGuardian special) {
			casterElement = special.Element;
			NPC.damage *= 2;
		}
		if (Kind is AttackKind.Frost or AttackKind.Whirl or AttackKind.Devil) GuardianFx.Ground(NPC.Bottom, Element);
		if (fromThreshold) {
			NPC.damage = NPC.damage * 44 / 30;
			// Her seeking shots are slower and more ordered, and hit harder for it.
			slowCap = Kind switch {
				AttackKind.Leaf => 4.2f, AttackKind.Ember => 3.6f, AttackKind.LightMote => 4f, AttackKind.Mirage => 3f,
				AttackKind.HolySerpent => 4.2f, AttackKind.LightFeather => 4f, _ => 0f
			};
			if (slowCap > 0f) NPC.damage = (int)(NPC.damage * 1.35f);
		}
		if (Kind == AttackKind.Whirl) NPC.damage /= 3;
	}

	private float slowCap;
	// Only the keeper's shots carry the extra glow; the three guardians keep their own look.
	private bool fromThreshold;

	// Serpent segments point at the one ahead, so follow the chain up to the caster.
	private ModNPC Caster() {
		NPC current = NPC;
		for (int i = 0; i < 16 && current.ModNPC is GuardianAttack; i++) {
			int index = (int)current.ai[1];
			if (index < 0 || index >= Main.maxNPCs || !Main.npc[index].active) return null;
			current = Main.npc[index];
		}
		return current.ModNPC;
	}

	// The keeper waits for her shots to end before the next cast, so hers are short lived.
	private int Span => fromThreshold ? Math.Min(240, BaseSpan) : BaseSpan;

	private int BaseSpan => Kind switch {
		AttackKind.Frost => 300,
		AttackKind.Steam => 120,
		AttackKind.LightMote or AttackKind.LightOrb => 150,
		AttackKind.Leaf or AttackKind.Devil => 360,
		_ => 480
	};

	// The guardian must still be angry; serpent segments live while the one ahead of them does.
	private bool Sustained() {
		int index = (int)NPC.ai[1];
		if (index < 0 || index >= Main.maxNPCs || !Main.npc[index].active) return false;
		return Main.npc[index].ModNPC is GuardianAttack || Main.npc[index].ModNPC is IGuardianCaster { IsFighting: true };
	}

	public override bool CheckActive() => false;

	public static int Spawn(NPC owner, AttackKind kind, Vector2 position, Vector2 velocity, int parent = -1, int variant = 0) {
		int index = NPC.NewNPC(owner.GetSource_FromAI(), (int)position.X, (int)position.Y, ModContent.NPCType<GuardianAttack>(),
			owner.whoAmI, (float)kind, parent < 0 ? owner.whoAmI : parent, variant, 0f, owner.target);
		if (index >= Main.maxNPCs) return -1;
		Main.npc[index].velocity = velocity;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: index);
		return index;
	}

	public static void Serpent(NPC owner, AttackKind kind, Vector2 position, Vector2 velocity, int segments) {
		int previous = -1;
		for (int i = 0; i < segments && (i == 0 || previous >= 0); i++)
			previous = Spawn(owner, kind, position - velocity.SafeNormalize(Vector2.UnitX) * (i * 16f), velocity, previous, i);
	}

	// The keeper's leaves catch fire a moment after they are thrown.
	private bool Kindled => Kind == AttackKind.Leaf && NPC.ai[2] == 2f && Age > 60;

	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) {
		switch (Kind) {
			case AttackKind.Whirl: target.velocity.Y = -12f; break;
			case AttackKind.Bubble: target.velocity.Y = -9f; target.AddBuff(BuffID.Wet, 180); break;
			case AttackKind.Jelly or AttackKind.WaterSerpent: target.AddBuff(BuffID.Wet, 180); break;
			case AttackKind.Frost: target.AddBuff(BuffID.Chilled, 150); break;
			case AttackKind.Seed: target.AddBuff(BuffID.Bleeding, 180); break;
			case AttackKind.Ember: target.AddBuff(BuffID.OnFire, 150); break;
			case AttackKind.Leaf when Kindled: target.AddBuff(BuffID.OnFire, 150); break;
			case AttackKind.Steam: target.AddBuff(BuffID.OnFire, 120); break;
			case AttackKind.Devil when NPC.ai[3] > 0f: target.AddBuff(BuffID.OnFire, 180); break;
		}
	}
}
