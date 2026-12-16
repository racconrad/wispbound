using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Cutscenes;

// One staged moment at a place in the world. Seen only: whatever it announces is decided by the server.
internal abstract class CutsceneShow
{
	public Vector2 At;
	public int Age;

	public virtual bool Done => Age >= Life;
	protected virtual int Life => 1;

	// How far this moment darkens the sky, 0 to 1.
	public virtual float Gloom => 0f;

	public virtual void Update() { }

	// The batch is already placed in the world.
	public virtual void Draw(SpriteBatch batch) { }

	protected static float Ramp(int age, int from, int to) => MathHelper.Clamp((age - from) / (float)(to - from), 0f, 1f);

	// Set while a stand-in bursts, so it does not also set off the effects of a real death.
	internal static bool Staging { get; private set; }

	// The game's own death gore for that creature, thrown wherever asked, from a stand-in that never enters the world.
	protected static void Chunks(int type, Vector2 at) {
		NPC stand = new();
		stand.SetDefaults(type);
		stand.Center = at;
		stand.life = 0;
		Staging = true;
		stand.HitEffect();
		Staging = false;
	}

	// A game item at its own size.
	protected static void Item(SpriteBatch batch, int type, Vector2 world, float rotation = 0f) {
		Main.instance.LoadItem(type);
		Texture2D texture = TextureAssets.Item[type].Value;
		batch.Draw(texture, (world - Main.screenPosition).Floor(), null, Color.White, rotation, texture.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}
}
