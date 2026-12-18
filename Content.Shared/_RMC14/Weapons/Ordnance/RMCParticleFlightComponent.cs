using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Weapons.Ordnance;

/// <summary>
/// Stores a scheduled particle effect on the entity that owns the flight.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(RMCOrdnanceParticleSystem))]
public sealed partial class RMCParticleFlightComponent : Component
{
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<RMCParticleEffectPrototype> Effect;

    [ViewVariables(VVAccess.ReadWrite)]
    public EntityCoordinates Target;

    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan? PlayAt;
}
