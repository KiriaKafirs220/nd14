using System.Numerics;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Sends the particle presentation of an explosion to nearby clients.
/// </summary>
[Serializable, NetSerializable]
public sealed class RMCExplosionParticlesEvent(RMCExplosionParticleData data) : EntityEventArgs
{
    public readonly RMCExplosionParticleData Data = data;
}

/// <summary>
/// Describes the center, material, and selected leading points of a blast for client particles.
/// </summary>
[Serializable, NetSerializable]
public readonly record struct RMCExplosionParticleData(
    MapCoordinates Position,
    ProtoId<RMCExplosionParticleProfilePrototype> Profile,
    int Radius,
    int? Surface,
    RMCExplosionSurface SurfaceKind,
    List<RMCExplosionWavePoint> Wave);

/// <summary>
/// A map position reached by the explosion, with a delay relative to the central flash.
/// </summary>
[Serializable, NetSerializable]
public readonly record struct RMCExplosionWavePoint(Vector2 Position, float Delay);
