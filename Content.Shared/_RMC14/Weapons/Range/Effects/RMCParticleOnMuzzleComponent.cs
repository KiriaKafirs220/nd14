using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Weapons.Range.Effects;

/// <summary>
/// Adds a configurable particle effect when the weapon's muzzle flash is shown.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCMuzzleParticleSystem))]
public sealed partial class RMCParticleOnMuzzleComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Effect;
}
