using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Remembers which way a charge was placed so its blast can fan out from the far side.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCExplosionSourceSystem))]
public sealed partial class RMCBreachingParticlesComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Effect;

    [DataField]
    public int RadialMinimumRadius = 5;

    [ViewVariables(VVAccess.ReadWrite)]
    public Angle? Direction;
}
