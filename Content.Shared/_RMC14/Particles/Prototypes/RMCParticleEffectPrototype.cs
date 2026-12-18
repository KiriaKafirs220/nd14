using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Particles.Prototypes;

/// <summary>
/// Defines the independent layers emitted by a single cosmetic effect.
/// </summary>
[Prototype("rmcParticleEffect")]
public sealed partial class RMCParticleEffectPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = null!;

    [DataField(required: true)]
    public List<RMCParticleLayer> Layers { get; private set; } = [];

    [DataField]
    public float MaxTrailGap { get; private set; } = 4f;
}
