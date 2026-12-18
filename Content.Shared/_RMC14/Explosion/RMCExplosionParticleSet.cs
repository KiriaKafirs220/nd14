using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Defines the wave and ordered epicenter effects for one surface.
/// </summary>
[DataDefinition]
public readonly partial record struct RMCExplosionParticleSet()
{
    [DataField]
    public ProtoId<RMCParticleEffectPrototype>? Wave { get; init; }

    [DataField]
    public RMCExplosionParticleRule[] Effects { get; init; } = [];
}
