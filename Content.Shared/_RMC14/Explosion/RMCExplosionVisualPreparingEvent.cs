using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Collects directional effects before the source of an explosion is deleted.
/// </summary>
[ByRefEvent]
public record struct RMCExplosionVisualPreparingEvent(RMCExplosionDirectionalVisual? Directional);

/// <summary>
/// Carries the source's directional visual after the source entity has been deleted.
/// </summary>
public readonly record struct RMCExplosionDirectionalVisual(
    ProtoId<RMCParticleEffectPrototype> Effect,
    Angle Direction,
    int RadialMinimumRadius);
