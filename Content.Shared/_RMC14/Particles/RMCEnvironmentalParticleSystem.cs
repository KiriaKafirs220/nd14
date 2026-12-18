using Content.Shared._RMC14.Particles.Components;
using Content.Shared.Destructible;
using Content.Shared.IgnitionSource;
using Content.Shared.Light;
using Robust.Shared.Map;
using Robust.Shared.Network;

namespace Content.Shared._RMC14.Particles;

/// <summary>
/// Updates cosmetic particles in response to ignition and breakage.
/// </summary>
public sealed class RMCEnvironmentalParticleSystem : EntitySystem
{
    [Dependency] private readonly INetManager _net = null!;
    [Dependency] private readonly RMCSharedParticleSystem _particles = null!;
    [Dependency] private readonly SharedTransformSystem _transform = null!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        SubscribeLocalEvent<RMCParticleOnIgnitionComponent, IgnitionEvent>(OnIgnition);
        SubscribeLocalEvent<RMCParticleOnBreakComponent, BreakageEventArgs>(OnBreak);
        SubscribeLocalEvent<RMCParticleOnBreakComponent, FixtureLightBrokenEvent>(OnLightBroken);
    }

    private void OnIgnition(Entity<RMCParticleOnIgnitionComponent> entity, ref IgnitionEvent args)
    {
        if (_net.IsClient)
            return;

        if (args.Ignite)
        {
            _particles.SetEmitter(entity, entity.Comp.Effect);
            return;
        }

        _particles.SetEmitter(entity, null);
    }

    private void OnBreak(Entity<RMCParticleOnBreakComponent> entity, ref BreakageEventArgs args)
    {
        PlayBreakEffect(entity, Color.White);
    }

    private void OnLightBroken(Entity<RMCParticleOnBreakComponent> entity, ref FixtureLightBrokenEvent args)
    {
        PlayBreakEffect(entity, args.Color);
    }

    private void PlayBreakEffect(Entity<RMCParticleOnBreakComponent> entity, Color tint)
    {
        if (_net.IsClient)
            return;

        var facing = _transform.GetWorldRotation(entity).GetCardinalDir();
        var offset = entity.Comp.OriginOffsets.GetValueOrDefault(facing, entity.Comp.OriginOffset);
        _particles.Play(entity.Comp.Effect, new EntityCoordinates(entity, offset), tint: tint);
    }
}
