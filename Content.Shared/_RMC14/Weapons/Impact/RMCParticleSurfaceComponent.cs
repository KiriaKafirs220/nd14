using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Weapons.Impact;

/// <summary>
/// Defines how a solid surface sheds fragments on impact and destruction.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCImpactParticleSystem))]
public sealed partial class RMCParticleSurfaceComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Impact;

    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Destruction;

    [DataField]
    public Color Tint = Color.White;
}
