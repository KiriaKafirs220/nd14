using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._RMC14.Particles;

/// <summary>
/// Contains the parameters for emitting a transient particle effect.
/// </summary>
[Serializable, NetSerializable]
public readonly record struct RMCParticleBurst(
    ProtoId<RMCParticleEffectPrototype> Effect,
    MapCoordinates Position,
    Angle Direction,
    Color Tint,
    float Intensity);
