namespace Content.Shared._RMC14.Shuttles.Landing.Events;

/// <summary>
/// Reports whether a dropship is approaching the destination receiving this event.
/// </summary>
[ByRefEvent]
public readonly record struct DropshipDestinationApproachEvent(bool Approaching);
