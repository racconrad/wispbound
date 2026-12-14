using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.Town;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Moon.Ui;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.NPCs.Town;

// Town NPC of the moon: sells for lunar tributes and blesses the weapon in your hand in exchange for them.
[AutoloadHead]
public class MoonPriestess : ModNPC
{
	private const string ShopName = "Shop";

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = Frames;
		NPCID.Sets.AttackType[Type] = 0;
		NPCID.Sets.AttackTime[Type] = 30;
		NPCID.Sets.AttackAverageChance[Type] = 10;
		NPCID.Sets.DangerDetectRange[Type] = 500;
		NPCID.Sets.NoTownNPCHappiness[Type] = true;
		NPCHappiness.Get(NPCID.Dryad).SetNPCAffection(Type, AffectionLevel.Love);
	}

	public override void SetDefaults() {
		NPC.townNPC = true;
		NPC.friendly = true;
		NPC.width = 18;
		NPC.height = 46;
		NPC.aiStyle = NPCAIStyleID.Passive;
		NPC.damage = 10;
		NPC.defense = 25;
		NPC.lifeMax = 250;
		NPC.knockBackResist = 0.5f;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.MoonPriestess"));

	// Frames of her sheet, top to bottom.
	private const int Stand = 0, Blink = 1, Talk = 2, Sit = 3, Raise = 4, Hold = 5, Walk = 6, WalkCount = 6, Frames = 12;
	private static bool Blinking => Main.GameUpdateCount % 200 < 8;

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		int frame;
		if (NPC.velocity.X != 0f && NPC.velocity.Y == 0f) {
			NPC.frameCounter += Math.Abs(NPC.velocity.X);
			frame = Walk + (int)(NPC.frameCounter / 7) % WalkCount;
		}
		else if (NPC.velocity.Y != 0f) frame = Walk;
		else if (Rite() is { } rite) frame = rite.timeLeft > MoonRiteProj.Duration - MoonRiteProj.RaiseTicks ? Raise : Hold;
		else if (NPC.ai[0] == 10f) frame = Talk;
		else if (NPC.GetGlobalNPC<TownInteractions>().Acting) frame = Raise;
		else if (NPC.ai[0] == 5f) frame = Sit;
		else if (BeingTalkedTo()) frame = Main.GameUpdateCount / 40 % 2 == 0 ? Talk : Blinking ? Blink : Stand;
		else frame = Blinking ? Blink : Stand;
		NPC.frame.Y = frame * frameHeight;
	}

	// She stays put while her panel is open or a rite is running.
	public override bool PreAI() {
		// She takes shape once the moonlight has touched the ground.
		if (NPC.alpha > 0 && ++NPC.localAI[3] > 30) NPC.alpha = Math.Max(0, NPC.alpha - 7);
		bool busy = Rite() != null || !Main.dedServ && Main.LocalPlayer.GetModPlayer<MoonAltarPlayer>().Priestess == NPC.whoAmI;
		if (busy) NPC.velocity.X = 0f;
		return !busy;
	}

	private Projectile Rite() {
		foreach (Projectile projectile in Main.ActiveProjectiles)
			if (projectile.type == ModContent.ProjectileType<MoonRiteProj>() && (int)projectile.ai[0] == NPC.whoAmI) return projectile;
		return null;
	}

	private bool BeingTalkedTo() {
		foreach (Player player in Main.ActivePlayers)
			if (player.talkNPC == NPC.whoAmI) return true;
		return false;
	}

	// She does not move in like the others: MoonArrival brings her down at night.
	public override bool CanTownNPCSpawn(int numTownNPCs) => false;

	public override void OnSpawn(IEntitySource source) {
		NPC.alpha = 255;
		Projectile.NewProjectile(source, NPC.Bottom, Vector2.Zero, ModContent.ProjectileType<MoonBeamProj>(), 0, 0f, Main.myPlayer);
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (NPC.life > 0 || Main.dedServ) return;
		// She leaves no body: only lunar dust.
		for (int i = 0; i < 70; i++)
			new SparkParticle(NPC.Center + Main.rand.NextVector2Circular(10f, 24f), Main.rand.NextVector2Circular(4f, 3f) - Vector2.UnitY,
				new Color(200, 218, 255), 1f, Main.rand.Next(30, 70), 0.95f).Emit();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback) {
		damage = 45;
		knockback = 4f;
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown) {
		cooldown = 30;
		randExtraCooldown = 20;
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay) {
		projType = ModContent.ProjectileType<MoonSlashProj>();
		attackDelay = 1;
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset) => multiplier = 11f;

	public override void ModifyNPCLoot(NPCLoot npcLoot) =>
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MoonCrescentBlade>(), 4));

	// Runes of water, light and night, and the moon women of old tales.
	public override List<string> SetNPCNameList() => new() {
		"Laguz", "Ansuz", "Berkana", "Algiz", "Sowilo", "Isa", "Dagaz", "Perthro", "Eihwaz",
		"Selene", "Hécate", "Nyx", "Zorya", "Ixchel", "Chang'e", "Arianrhod", "Hina", "Coyolxauhqui",
	};

	// The first time a character talks to her she explains the tributes and the blessing.
	public override string GetChat() {
		MoonAltarPlayer altar = Main.LocalPlayer.GetModPlayer<MoonAltarPlayer>();
		if (!altar.heard) {
			altar.heard = true;
			return Language.GetTextValue("Mods.Wispbound.Moon.Chat1");
		}
		if (MoonDryadBond.Active(NPC) && Main.rand.NextBool(3)) return Language.GetTextValue("Mods.Wispbound.Moon.Distrust");
		Item held = Main.LocalPlayer.HeldItem;
		// She reads the tide of the weapon in hand, or names tonight's moon.
		if (held.TryGetGlobalItem(out MoonBlessing worn) && worn.Kind != Blessing.None && Main.rand.NextBool(2))
			return Language.GetTextValue("Mods.Wispbound.Moon.ChatTide", MoonBlessing.Name(worn.Kind), (int)(worn.Tide * 100f));
		if (!Main.dayTime && Main.rand.NextBool(3))
			return Language.GetTextValue("Mods.Wispbound.Moon.ChatTonight", MoonBlessing.Name((Blessing)(Main.moonPhase + 1)));
		return Language.GetTextValue("Mods.Wispbound.Moon.Chat" + Main.rand.Next(1, 4));
	}

	public override void SetChatButtons(ref string button, ref string button2) {
		button = Language.GetTextValue("LegacyInterface.28");
		button2 = Language.GetTextValue("Mods.Wispbound.Moon.BlessingButton");
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName) {
		if (firstButton) shopName = ShopName;
		else Main.LocalPlayer.GetModPlayer<MoonAltarPlayer>().Show(NPC);
	}

	public override void AddShops() {
		NPCShop shop = new(Type, ShopName);
		MoonShop.Fill(Mod, shop);
		shop.Register();
	}
}
