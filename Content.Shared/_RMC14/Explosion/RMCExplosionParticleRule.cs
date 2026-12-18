using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Selects an epicenter effect for an inclusive range of blast radii in tiles.
/// </summary>
[DataDefinition]
public readonly partial record struct RMCExplosionParticleRule
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Effect { get; init; }

    [DataField]
    public int MinRadius { get; init; }

    [DataField]
    public int? MaxRadius { get; init; }

    /// <summary>
    /// Tints this effect with the underlying tile color and skips it when no tile is available.
    /// </summary>
    [DataField]
    public bool UseTileTint { get; init; }

    /// <summary>
    /// Returns whether the blast radius is within the configured bounds.
    /// </summary>
    public bool MatchesRadius(int radius) =>
        radius >= MinRadius && (MaxRadius is null || radius <= MaxRadius);
}
