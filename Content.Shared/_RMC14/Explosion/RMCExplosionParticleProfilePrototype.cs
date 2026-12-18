using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Defines the particle layers used for different blast sizes and surfaces.
/// </summary>
[Prototype("rmcExplosionParticleProfile")]
public sealed partial class RMCExplosionParticleProfilePrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = null!;

    [DataField(required: true)]
    public Dictionary<RMCExplosionSurface, RMCExplosionParticleSet> Surfaces { get; private set; } = [];
}
