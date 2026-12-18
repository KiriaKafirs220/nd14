using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared._RMC14.Xenonids.Pheromones;

// Adapted from Tornado Tech's TTMC14 pheromone tower (0de69fd16d92386d905f74a78927c86492fbe202).
// See LICENSE-TTMC14.TXT.
[RegisterComponent, NetworkedComponent]
public sealed partial class XenoPheromoneTowerComponent : Component;

[Serializable, NetSerializable]
public enum XenoPheromoneTowerAppearance : byte
{
    Mode,
}
