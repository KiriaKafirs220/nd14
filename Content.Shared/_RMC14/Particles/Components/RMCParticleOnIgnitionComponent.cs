using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Particles.Components;

/// <summary>
/// Configures a particle emitter for the time an item is lit.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCEnvironmentalParticleSystem))]
public sealed partial class RMCParticleOnIgnitionComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Effect;
}
