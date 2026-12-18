using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Map;
using Content.Shared._RMC14.Water;
using Content.Shared.Maps;
using Content.Shared.Sticky;
using Robust.Shared.Map;
using Robust.Shared.Network;

namespace Content.Shared._RMC14.Explosion;

/// <summary>
/// Tracks charge placement and selects particle effects for aircraft impacts.
/// </summary>
public sealed class RMCExplosionSourceSystem : EntitySystem
{
    [Dependency] private readonly SharedMapSystem _map = null!;
    [Dependency] private readonly INetManager _net = null!;
    [Dependency] private readonly RMCSharedParticleSystem _particles = null!;
    [Dependency] private readonly RMCMapSystem _rmcMap = null!;
    [Dependency] private readonly ITileDefinitionManager _tiles = null!;
    [Dependency] private readonly SharedTransformSystem _transform = null!;
    [Dependency] private readonly RMCWaterSystem _water = null!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RMCBreachingParticlesComponent, EntityStuckEvent>(OnChargeStuck);
        SubscribeLocalEvent<RMCBreachingParticlesComponent, EntityUnstuckEvent>(OnChargeUnstuck);
        SubscribeLocalEvent<RMCBreachingParticlesComponent, RMCExplosionVisualPreparingEvent>(OnPrepareCharge);
        SubscribeLocalEvent<RMCStrafeImpactComponent, MapInitEvent>(OnStrafeImpact);
    }

    private void OnPrepareCharge(Entity<RMCBreachingParticlesComponent> charge, ref RMCExplosionVisualPreparingEvent args)
    {
        if (_net.IsClient)
            return;

        if (charge.Comp.Direction is { } direction)
        {
            args.Directional = new RMCExplosionDirectionalVisual(charge.Comp.Effect, direction,
                charge.Comp.RadialMinimumRadius);
        }
    }

    private void OnChargeStuck(Entity<RMCBreachingParticlesComponent> charge, ref EntityStuckEvent args)
    {
        if (_net.IsClient)
            return;

        var push = _transform.GetWorldPosition(charge) - _transform.GetWorldPosition(args.User);
        charge.Comp.Direction = push.LengthSquared() > 0.01f ? push.ToWorldAngle() : null;
    }

    private void OnChargeUnstuck(Entity<RMCBreachingParticlesComponent> charge, ref EntityUnstuckEvent args)
    {
        if (_net.IsClient)
            return;

        charge.Comp.Direction = null;
    }

    private void OnStrafeImpact(Entity<RMCStrafeImpactComponent> impact, ref MapInitEvent args)
    {
        if (_net.IsClient)
            return;

        var position = _transform.GetMapCoordinates(impact);
        _particles.Play(impact.Comp.Impact, position);
        if (IsWater(position))
        {
            _particles.Play(impact.Comp.Water, position);
            return;
        }

        if (!_map.TryFindGridAt(position, out var gridUid, out var grid))
            return;

        var coordinates = _transform.ToCoordinates(gridUid, position);
        if (!_map.TryGetTileRef(gridUid, grid, coordinates, out var tile) || tile.Tile.IsEmpty ||
            !_tiles.TryGetDefinition(tile.Tile.TypeId, out var definition))
            return;

        var surface = (definition as ContentTileDefinition)?.ExplosionSurface ?? RMCExplosionSurface.Dust;
        if (surface == RMCExplosionSurface.Water)
        {
            _particles.Play(impact.Comp.Water, position);
            return;
        }

        var tint = surface == RMCExplosionSurface.Snow ? Color.White : impact.Comp.DustTint;
        _particles.Play(impact.Comp.Dust, position, tint: tint);
    }

    /// <summary>
    /// Returns whether an anchored water entity covers the impact position.
    /// </summary>
    public bool IsWater(MapCoordinates position)
    {
        var anchored = _rmcMap.GetAnchoredEntitiesEnumerator(position);
        while (anchored.MoveNext(out var uid))
        {
            if (TryComp(uid, out RMCWaterComponent? water) && _water.CanCollide((uid, water), uid))
                return true;
        }

        return false;
    }
}
