using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Shuttles.Landing.Events;
using Robust.Shared.Network;

namespace Content.Shared._RMC14.Shuttles.Landing;

/// <summary>
/// Controls configured landing emitters during a dropship's approach.
/// </summary>
public sealed class RMCDropshipLandingParticleSystem : EntitySystem
{
    [Dependency] private readonly INetManager _net = null!;
    [Dependency] private readonly RMCSharedParticleSystem _particles = null!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RMCDropshipLandingParticlesComponent, DropshipDestinationApproachEvent>(OnApproach);
    }

    private void OnApproach(
        Entity<RMCDropshipLandingParticlesComponent> destination,
        ref DropshipDestinationApproachEvent args)
    {
        if (_net.IsClient)
            return;

        if (args.Approaching)
        {
            _particles.SetEmitter(destination, destination.Comp.Effect);
            return;
        }

        _particles.SetEmitter(destination, null);
    }
}
