using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Resonance
{
	public class ResonanceGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public Mark Mark { get; set; }
		public HitClass HitClass { get; set; }
		public int SourceItemType { get; set; }
		public bool IsWhip { get; set; }
		public bool IsMinion { get; set; }
		public bool Ineligible { get; set; }

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (projectile.ModProjectile is global::Wispbound.Content.Projectiles.ReactionBolt) { Ineligible = true; return; }
			IsWhip = ProjectileID.Sets.IsAWhip[projectile.type];
			IsMinion = projectile.minion || projectile.sentry
				|| ProjectileID.Sets.MinionShot[projectile.type]
				|| ProjectileID.Sets.SentryShot[projectile.type];
			HitClass = MarkResolver.ResolveClass(projectile.DamageType);
			if (IsWhip)
				HitClass = HitClass.Summon;

			if (source is EntitySource_ItemUse_WithAmmo ammoSource) {
				SourceItemType = ammoSource.Item?.type ?? 0;
				Item ammoSample = ammoSource.AmmoItemIdUsed > 0 && ContentSamples.ItemsByType.TryGetValue(ammoSource.AmmoItemIdUsed, out Item a) ? a : null;
				Mark ammoMark = MarkResolver.ResolveItem(ammoSample);
				Mark = ammoMark != Mark.None ? ammoMark : MarkResolver.ResolveItem(ammoSource.Item);
			}
			else if (source is EntitySource_ItemUse itemUse && itemUse.Item != null) {
				SourceItemType = itemUse.Item.type;
				Mark = MarkResolver.ResolveItem(itemUse.Item);
			}
			else if (source is EntitySource_Parent parent && parent.Entity is Projectile parentProj) {
				var pState = parentProj.GetGlobalProjectile<ResonanceGlobalProjectile>();
				Mark = pState.Mark;
				SourceItemType = pState.SourceItemType;
				if (HitClass == HitClass.None)
					HitClass = pState.HitClass;
			}

			if (projectile.ModProjectile is IMarkSource explicitSource && explicitSource.Mark != Mark.None) Mark = explicitSource.Mark;

			// A projectile from a below-floor weapon (or its children) stays unmarked instead of falling back to its type.
			Ineligible = SourceItemType > 0 && !(projectile.ModProjectile is IMarkSource)
				&& !MarkResolver.IsEligible(ContentSamples.ItemsByType[SourceItemType]);
			if (Ineligible) Mark = Mark.None;
			else if (Mark == Mark.None)
				Mark = MarkResolver.ResolveProjectile(projectile);
		}
	}
}
