using Robust.Shared.Map;

namespace Content.Shared._RMC14.Weapons.Ordnance.Events;

/// <summary>
/// Reports a pending impact to subscribers on the ammunition entity.
/// </summary>
[ByRefEvent]
public readonly record struct RMCOrdnanceScheduledEvent(EntityUid Flight, EntityCoordinates Target, TimeSpan ImpactAt);
