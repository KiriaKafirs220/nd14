using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Weapons.Impact;

/// <summary>
/// Selects the particle effect played by an entity when its projectile or thrown impact is confirmed.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCImpactParticleSystem))]
public sealed partial class RMCParticleOnImpactComponent : Component
{
    [DataField]
    public ProtoId<RMCParticleEffectPrototype>? Effect;

    /// <summary>
    /// Color applied to layers that accept tint.
    /// </summary>
    [DataField]
    public Color Tint = Color.White;

    [DataField]
    public ProtoId<RMCParticleEffectPrototype>? Trail;

    [DataField]
    public bool UseTargetSurface;

    [DataField]
    public bool PlayOnLand;

    [DataField]
    public bool TrailRequiresPrimed;
}
