using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Common.Systems.Sky;

public sealed class IriyEncounter : ModSystem
{
    public static int Clock { get; private set; } = -IriyScore.OpeningTicks;
    public static int Phase { get; private set; }
    public static Vector2 Anchor { get; private set; }
    public static bool Spawning { get; set; }
    public static int DeathMask { get; private set; }
    public static int RewardNpc { get; private set; } = -1;
    private static readonly IriyParticipation participation = new(Main.maxPlayers);
    private static ulong lastTick = ulong.MaxValue;
    private static bool updateSucceeded;
    // Ticks left of a /vfxtest preview: the choir's hazards live outside a fight and the player is kept immune.
    public static int Preview { get; private set; }
    public static bool Harmless => Clock < 0 && Preview <= 0;

    internal static void StartPreview(Vector2 anchor, int ticks) {
        Anchor = anchor;
        Preview = System.Math.Max(Preview, ticks);
    }

    public override void PostUpdateEverything() {
        if (Preview <= 0) return;
        Preview--;
        if (Main.netMode != NetmodeID.Server) Main.LocalPlayer.SetImmuneTimeForAllTypes(2);
    }
    public static int Beat => IriyScore.Beat(Clock);
    public static int Attack => IriyScore.Attack(Clock, Phase);

    public override void ClearWorld() {
        Begin(Vector2.Zero);
        Preview = 0;
    }

    public static void Begin(Vector2 anchor) {
        Clock = -IriyScore.OpeningTicks;
        Phase = DeathMask = 0;
        RewardNpc = -1;
        participation.Reset();
        Anchor = anchor;
        lastTick = ulong.MaxValue;
        updateSucceeded = false;
    }

    public static void Receive(int clock, int phase, Vector2 anchor) {
        Clock = clock;
        Phase = phase;
        Anchor = anchor;
    }

    public static NPC Living(bool solar) => IriyBossHelper.FindLivingPartner(
        solar ? ModContent.NPCType<Alkonost>() : ModContent.NPCType<Sirin>());

    public static bool Update(NPC self) {
        if (!self.active) return false;
        if (lastTick == Main.GameUpdateCount) return updateSucceeded && self.HasValidTarget;
        lastTick = Main.GameUpdateCount;
        updateSucceeded = false;
        bool authority = Main.netMode != NetmodeID.MultiplayerClient;
        self.TargetClosest(false);
        if (!self.HasValidTarget || Vector2.DistanceSquared(self.Center, Main.player[self.target].Center) > 2400f * 2400f) {
            if (authority) Abandon();
            return false;
        }
        NPC sun = Living(true), moon = Living(false);
        int count = (sun != null ? 1 : 0) + (moon != null ? 1 : 0);
        Player player = Main.player[self.target];
        if (authority) {
            int life = (sun?.life ?? 0) + (moon?.life ?? 0);
            int max = (sun?.lifeMax ?? 0) + (moon?.lifeMax ?? 0);
            int next = IriyScore.PhaseFor(Phase, life, max, count);
            if (next > Phase) {
                Phase = next;
                Clock = next == 2 ? -IriyScore.MourningTicks : -IriyScore.TellTicks;
                ClearHazards();
                Announce(next == 2 ? (sun != null ? "SolarWrath" : "LunarLament") : "Counterpoint");
            }
        }
        Clock++;
        // The arena centre follows the player all the time, so the sisters and their patterns never aim at a spot
        // the player left seconds ago. Feathers already in the air are never cleared between verses.
        Anchor = Clock == 0 ? player.Center : Vector2.Lerp(Anchor, player.Center, 0.07f);
        foreach (NPC boss in new[] { sun, moon }) {
            if (boss == null) continue;
            boss.target = self.target;
            boss.ai[0] = Phase;
            boss.ai[1] = Attack;
            boss.ai[2] = Clock;
            boss.dontTakeDamage = Harmless;
            if (authority && (Clock % 60 == 0 || Clock == -89 || Clock == -47)) boss.netUpdate = true;
        }
        updateSucceeded = true;
        return true;
    }

    public static void BeginDeath() {
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        ClearHazards();
        if (Phase == 2) return;
        Phase = 2;
        Clock = -IriyScore.MourningTicks;
        NPC sun = Living(true), moon = Living(false);
        foreach (NPC boss in new[] { sun, moon }) {
            if (boss == null) continue;
            boss.ai[0] = Phase;
            boss.ai[1] = Attack;
            boss.ai[2] = Clock;
            boss.dontTakeDamage = true;
            boss.netUpdate = true;
        }
        if (sun != null || moon != null) Announce(sun != null ? "SolarWrath" : "LunarLament");
    }

    public static void MarkDeath(NPC npc, bool solar) {
        if (Main.netMode == NetmodeID.MultiplayerClient ||
            (DeathMask & (solar ? 1 : 2)) != 0) return;
        participation.Capture(npc.playerInteraction);
        DeathMask = IriyScore.NextDeathMask(DeathMask, solar);
        if (DeathMask == 3) IriyWeather.Decree(solar);
        if (DeathMask == 3 && RewardNpc < 0) {
            RewardNpc = npc.whoAmI;
            participation.ApplyTo(npc.playerInteraction);
        }
        ClearHazards();
    }

    public static void ClearHazards() {
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        foreach (Projectile p in Main.projectile) {
            if (!p.active || p.ModProjectile is not (ChoirFeather or ChoirWave or ChoirBell or ChoirOrb or ChoirSpirit)) continue;
            p.hostile = false;
            p.Kill();
        }
    }

    private static void Abandon() {
        ClearHazards();
        participation.Reset();
        RewardNpc = -1;
        foreach (NPC boss in Main.npc) {
            if (!boss.active || (boss.type != ModContent.NPCType<Alkonost>() &&
                boss.type != ModContent.NPCType<Sirin>())) continue;
            boss.active = false;
            if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: boss.whoAmI);
        }
    }

    public static void Announce(string name) {
        string key = "Mods.Wispbound.Sky." + name;
        Color color = new(236, 216, 255);
        if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
        else if (Main.netMode == NetmodeID.SinglePlayer) Main.NewText(Language.GetTextValue(key), color);
    }
}
