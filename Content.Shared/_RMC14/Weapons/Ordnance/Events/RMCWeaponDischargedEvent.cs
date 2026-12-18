using Robust.Shared.Map;

namespace Content.Shared._RMC14.Weapons.Ordnance.Events;

/// <summary>
/// Reports the origin and direction of a weapon's completed discharge.
/// </summary>
[ByRefEvent]
public readonly record struct RMCWeaponDischargedEvent(MapCoordinates Origin, Angle Direction = default);
