using System.Numerics;
using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Particles.Components;

/// <summary>
/// Configures a cosmetic burst when an entity or its light breaks.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCEnvironmentalParticleSystem))]
public sealed partial class RMCParticleOnBreakComponent : Component
{
    [DataField(required: true)]
    public ProtoId<RMCParticleEffectPrototype> Effect;

    /// <summary>
    /// Burst origin in entity-local coordinates.
    /// </summary>
    [DataField]
    public Vector2 OriginOffset;

    /// <summary>
    /// Overrides the burst origin for sprites whose visible centers vary by facing.
    /// </summary>
    [DataField]
    public Dictionary<Direction, Vector2> OriginOffsets = new();
}
