using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Particles.Components;

/// <summary>
/// Plays a cosmetic effect at the entity's current position while the emitter is enabled.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(RMCSharedParticleSystem))]
public sealed partial class RMCParticleEmitterComponent : Component
{
    [DataField, AutoNetworkedField]
    public ProtoId<RMCParticleEffectPrototype> Effect;

    [DataField, AutoNetworkedField]
    public bool Enabled = true;

    /// <summary>
    /// Modulates layers that accept tint.
    /// </summary>
    [DataField, AutoNetworkedField]
    public Color Tint = Color.White;

    /// <summary>
    /// Samples the emitter's local point light for particles that accept tint.
    /// </summary>
    [DataField]
    public bool UseLightColor;

    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<RMCParticleEffectPrototype>? PlayingEffect;

    [ViewVariables(VVAccess.ReadWrite)]
    public MapCoordinates PreviousPosition;

    [ViewVariables(VVAccess.ReadWrite)]
    public float Age;
}
