using Robust.Shared.Serialization;

namespace Content.Shared._RMC14.Particles.Events;

/// <summary>
/// Requests a transient effect at a map position or at a visible entity on receiving clients.
/// </summary>
[Serializable, NetSerializable]
public sealed class RMCParticleBurstEvent(RMCParticleBurst burst, NetEntity? origin = null) : EntityEventArgs
{
    public readonly RMCParticleBurst Burst = burst;
    public readonly NetEntity? Origin = origin;
}
