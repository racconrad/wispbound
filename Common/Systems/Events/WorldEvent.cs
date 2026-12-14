using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Systems.Events;

public enum EventId : byte { None, KupalaNight, MillFlood, SkyStorm, WildHunt, PoludnitsaHour }

/// <summary>One world event. Every hook runs on the server (or single player) only.</summary>
internal abstract class WorldEvent
{
	private int emptyTicks;

	/// <summary>Called once per second while no event runs.</summary>
	public virtual bool RollTrigger() => false;

	public virtual bool CanSummon(Player player) => false;

	public virtual void Begin() => emptyTicks = 0;

	public abstract void Update();

	public virtual void OnKill(NPC npc) { }

	public virtual void Cleanup(bool won) { }

	/// <summary>True after ten seconds without anyone taking part.</summary>
	protected bool Abandoned(bool anyone) {
		emptyTicks = anyone ? 0 : emptyTicks + 1;
		return emptyTicks > 600;
	}

	protected static Vector2 Anchor {
		get => EventSystem.Anchor;
		set => EventSystem.Anchor = value;
	}
}
