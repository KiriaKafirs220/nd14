using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Weapons.Range.Effects;

/// <summary>
/// Plays particles when a weapon reports a completed discharge.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCWeaponParticleSystem))]
public sealed partial class RMCParticleOnDischargeComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Effect;

    [DataField]
    public float ForwardOffset;
}
