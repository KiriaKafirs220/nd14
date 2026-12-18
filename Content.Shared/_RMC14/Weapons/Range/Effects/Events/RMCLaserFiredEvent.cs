using System.Numerics;
using Robust.Shared.Map;

namespace Content.Shared._RMC14.Weapons.Range.Effects.Events;

/// <summary>
/// Reports the resolved path of a laser on the projectile entity.
/// </summary>
[ByRefEvent]
public readonly record struct RMCLaserFiredEvent(MapCoordinates Origin, MapCoordinates End, Vector2 Direction, bool Hit);
