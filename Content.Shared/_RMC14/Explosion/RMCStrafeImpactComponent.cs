using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Plays a terrain-specific particle burst at an aircraft cannon impact.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCExplosionSourceSystem))]
public sealed partial class RMCStrafeImpactComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Impact;

    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Dust;

    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Water;

    [DataField]
    public Color DustTint = Color.White;
}
