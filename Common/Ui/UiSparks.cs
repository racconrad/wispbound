using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Ui;

// Motes living on an interface panel, so a click visibly does something. Updated as they are drawn.
internal sealed class UiSparks
{
	private struct Spark
	{
		public Vector2 At, Speed;
		public Vector2? Goal;
		public Color Color;
		public int Age, Life;
	}

	private readonly List<Spark> sparks = new();

	public void Clear() => sparks.Clear();

	public void Add(Vector2 at, Vector2 speed, Color color, int life) =>
		sparks.Add(new Spark { At = at, Speed = speed, Color = color, Life = life });

	public void Burst(Vector2 at, Color color, int count, float speed = 5f) {
		for (int i = 0; i < count; i++)
			Add(at, Main.rand.NextVector2Circular(speed, speed), color, Main.rand.Next(24, 44));
	}

	// Motes that leave one after another and are drawn to the goal.
	public void Flow(Vector2 from, Vector2 to, Color color, int count) {
		for (int i = 0; i < count; i++)
			sparks.Add(new Spark { At = from + Main.rand.NextVector2Circular(8f, 8f), Speed = Main.rand.NextVector2Circular(4f, 4f),
				Goal = to, Color = color, Age = -i, Life = 40 });
	}

	public void Draw(SpriteBatch sb) {
		for (int i = sparks.Count - 1; i >= 0; i--) {
			Spark spark = sparks[i];
			if (++spark.Age >= spark.Life) {
				sparks.RemoveAt(i);
				continue;
			}
			if (spark.Age >= 0) {
				spark.Speed = spark.Goal is { } goal ? Vector2.Lerp(spark.Speed, (goal - spark.At) * 0.16f, 0.14f) : spark.Speed * 0.93f;
				spark.At += spark.Speed;
				float fade = 1f - MathF.Pow(spark.Age / (float)spark.Life, 2f);
				Dot(sb, spark.At, 6, (spark.Color with { A = 0 }) * fade);
				Dot(sb, spark.At, 2, (Color.White with { A = 0 }) * fade);
			}
			sparks[i] = spark;
		}
	}

	private static void Dot(SpriteBatch sb, Vector2 at, int size, Color color) =>
		sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X - size / 2, (int)at.Y - size / 2, size, size), color);
}
