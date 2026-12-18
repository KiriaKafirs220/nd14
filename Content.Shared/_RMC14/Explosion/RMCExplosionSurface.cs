using Robust.Shared.Serialization;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Selects the particles produced when an explosion strikes a tile.
/// </summary>
[Serializable, NetSerializable]
public enum RMCExplosionSurface : byte
{
    Dust,
    Snow,
    Water,
}
