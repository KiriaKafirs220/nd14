using System.Numerics;
using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Projectiles.Penetration;
using Content.Shared.Body.Components;
using Content.Shared.Destructible;
using Content.Shared.Explosion.Components;
using Content.Shared.Throwing;
using Robust.Shared.Map;
using Robust.Shared.Network;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Systems;

namespace Content.Shared._RMC14.Weapons.Impact;

/// <summary>
/// Plays particle effects for confirmed impacts, thrown items, and destroyed surfaces.
/// </summary>
public sealed class RMCImpactParticleSystem : EntitySystem
{
    [Dependency] private readonly RMCSharedParticleSystem _particles = null!;
    [Dependency] private readonly INetManager _net = null!;
    [Dependency] private readonly SharedPhysicsSystem _physics = null!;
    [Dependency] private readonly SharedTransformSystem _transform = null!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RMCParticleOnImpactComponent, AfterProjectileHitEvent>(OnProjectileImpact);

        SubscribeLocalEvent<RMCParticleOnImpactComponent, ThrowDoHitEvent>(OnThrownImpact);
        SubscribeLocalEvent<RMCParticleOnImpactComponent, LandEvent>(OnThrownLand);
        SubscribeLocalEvent<RMCParticleOnImpactComponent, ThrownEvent>(OnThrow);
        SubscribeLocalEvent<RMCParticleOnImpactComponent, StopThrowEvent>(OnStopThrow);

        SubscribeLocalEvent<RMCParticleSurfaceComponent, DestructionEventArgs>(OnSurfaceDestruction);
    }

    private void OnProjectileImpact(Entity<RMCParticleOnImpactComponent> projectile, ref AfterProjectileHitEvent args)
    {
        if (_net.IsClient || projectile.Comp.Effect is not { } effect)
            return;

        var intensity = 1f;
        if (projectile.Comp.UseTargetSurface)
        {
            if (HasComp<BloodstreamComponent>(args.Target))
                return;

            var damage = args.Projectile.Comp.Damage.GetTotal().Float();
            if (damage <= 0f)
                return;

            intensity = float.Clamp(damage / 38f, 0.55f, 1.55f);
        }

        var transform = Transform(projectile);
        var velocity = _physics.GetMapLinearVelocity(projectile);

        var forward = velocity.LengthSquared() > 0.01f
            ? Vector2.Normalize(velocity)
            : _transform.GetWorldRotation(transform).ToWorldVec();

        var normal = args.Normal.LengthSquared() > 0.01f
            ? Vector2.Normalize(args.Normal)
            : -forward;

        if (Vector2.Dot(normal, forward) > 0f)
            normal = -normal;

        var impact = args.Position + normal * 0.09f;
        var direction = Vector2.Reflect(forward, normal);
        var scatter = (direction + normal).ToWorldAngle();
        var tint = projectile.Comp.Tint;

        if (projectile.Comp.UseTargetSurface && TryComp(args.Target, out RMCParticleSurfaceComponent? surface))
        {
            if (args.Normal.LengthSquared() <= 0.01f)
            {
                impact = GetSurfaceEntry(args.Target, args.Position, forward) + normal * 0.09f;
            }

            effect = surface.Impact;
            tint *= surface.Tint;
        }

        _particles.Play(effect, new MapCoordinates(impact, transform.MapID), scatter, tint, intensity);
    }

    private Vector2 GetSurfaceEntry(EntityUid target, Vector2 impact, Vector2 forward)
    {
        var bounds = _physics.GetWorldAABB(target);
        if (!bounds.Contains(impact))
            return impact;

        // A sensor collision can report the projectile center with no contact manifold.
        var ray = new Ray(impact - forward * (bounds.Size.Length() + 0.1f), forward);
        return ray.Intersects(bounds, out _, out var entry) ? entry : impact;
    }

    private void OnThrownImpact(Entity<RMCParticleOnImpactComponent> thrown, ref ThrowDoHitEvent args)
    {
        if (_net.IsClient || thrown.Comp.PlayOnLand || thrown.Comp.Effect is not { } effect)
            return;

        _particles.Play(effect, _transform.GetMapCoordinates(thrown));
    }

    private void OnThrownLand(Entity<RMCParticleOnImpactComponent> thrown, ref LandEvent args)
    {
        if (_net.IsClient)
            return;

        StopTrail(thrown);

        if (thrown.Comp.PlayOnLand && thrown.Comp.Effect is { } effect)
            _particles.Play(effect, _transform.GetMapCoordinates(thrown));
    }

    private void OnThrow(Entity<RMCParticleOnImpactComponent> thrown, ref ThrownEvent args)
    {
        if (_net.IsClient || thrown.Comp.Trail is not { } trail)
            return;

        if (thrown.Comp.TrailRequiresPrimed && !HasComp<ActiveTimerTriggerComponent>(thrown))
            return;

        _particles.SetEmitter(thrown, trail);
    }

    private void OnStopThrow(Entity<RMCParticleOnImpactComponent> thrown, ref StopThrowEvent args)
    {
        if (_net.IsClient)
            return;

        StopTrail(thrown);
    }

    private void StopTrail(Entity<RMCParticleOnImpactComponent> thrown)
    {
        if (thrown.Comp.Trail is not null)
            _particles.SetEmitter(thrown, null);
    }

    private void OnSurfaceDestruction(Entity<RMCParticleSurfaceComponent> surface, ref DestructionEventArgs args)
    {
        if (_net.IsClient)
            return;

        _particles.Play(surface.Comp.Destruction, _transform.GetMapCoordinates(surface), tint: surface.Comp.Tint);
    }
}
