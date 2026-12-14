using System;

namespace Wispbound.Common.Systems.Sky;

internal sealed class IriyParticipation(int playerCount)
{
    private readonly bool[] participants = new bool[playerCount];

    public void Capture(bool[] interaction) {
        for (int i = 0; i < Math.Min(participants.Length, interaction.Length); i++)
            participants[i] |= interaction[i];
    }

    public void ApplyTo(bool[] interaction) {
        for (int i = 0; i < Math.Min(participants.Length, interaction.Length); i++)
            interaction[i] |= participants[i];
    }

    public void Reset() => Array.Clear(participants);
}
