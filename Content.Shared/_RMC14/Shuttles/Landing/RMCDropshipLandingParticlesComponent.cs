using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Shuttles.Landing;

/// <summary>
/// Configures a looping particle effect for a dropship destination during approach.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCDropshipLandingParticleSystem))]
public sealed partial class RMCDropshipLandingParticlesComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Effect;
}
