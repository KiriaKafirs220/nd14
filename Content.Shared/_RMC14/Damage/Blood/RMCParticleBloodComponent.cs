using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Damage.Blood;

/// <summary>
/// Supplies the colors and cooldown for cosmetic blood droplets and gib mist.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCBloodParticleSystem))]
public sealed partial class RMCParticleBloodComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Spray;

    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> GibMist;

    [DataField]
    public Color Color = Color.White;

    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan NextSpray;
}
