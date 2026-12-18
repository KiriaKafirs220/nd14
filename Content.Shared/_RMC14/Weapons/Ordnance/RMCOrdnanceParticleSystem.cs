using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Weapons.Ordnance.Events;
using Robust.Shared.Network;
using Robust.Shared.Timing;

namespace Content.Shared._RMC14.Weapons.Ordnance;

/// <summary>
/// Schedules cosmetic effects during the flight of configured ammunition.
/// </summary>
public sealed class RMCOrdnanceParticleSystem : EntitySystem
{
    [Dependency] private readonly INetManager _net = null!;
    [Dependency] private readonly RMCSharedParticleSystem _particles = null!;
    [Dependency] private readonly IGameTiming _timing = null!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RMCParticleOnApproachComponent, RMCOrdnanceScheduledEvent>(OnOrdnanceScheduled);
    }

    private void OnOrdnanceScheduled(Entity<RMCParticleOnApproachComponent> ammo, ref RMCOrdnanceScheduledEvent args)
    {
        if (_net.IsClient)
            return;

        var flight = EnsureComp<RMCParticleFlightComponent>(args.Flight);
        flight.Effect = ammo.Comp.Effect;
        flight.Target = args.Target;
        flight.PlayAt = args.ImpactAt - ammo.Comp.LeadTime;
    }

    /// <inheritdoc/>
    public override void Update(float frameTime)
    {
        if (_net.IsClient)
            return;

        var flights = EntityQueryEnumerator<RMCParticleFlightComponent>();
        while (flights.MoveNext(out var uid, out var flight))
        {
            if (flight.PlayAt is not { } playAt || _timing.CurTime < playAt)
                continue;

            flight.PlayAt = null;
            if (!TerminatingOrDeleted(flight.Target.EntityId))
            {
                _particles.Play(flight.Effect, flight.Target);
            }

            RemCompDeferred<RMCParticleFlightComponent>(uid);
        }
    }
}
