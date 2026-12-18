using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Weapons.Range.Effects;

/// <summary>
/// Adds muzzle and impact particles to a laser and defines their tint.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCWeaponParticleSystem))]
public sealed partial class RMCParticleOnLaserComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Muzzle;

    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Impact;

    [DataField]
    public Color Tint = Color.White;
}
