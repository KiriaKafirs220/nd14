using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Weapons.Ordnance;

/// <summary>
/// Configures a particle effect to play before the ammunition's scheduled impact.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCOrdnanceParticleSystem))]
public sealed partial class RMCParticleOnApproachComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Effect;

    [DataField(required: true)]
    public TimeSpan LeadTime;
}
