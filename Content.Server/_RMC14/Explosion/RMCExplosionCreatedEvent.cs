using Content.Server.Explosion.EntitySystems;
using Content.Shared._RMC14.Explosion;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Server._RMC14.Explosion;

[ByRefEvent]
internal readonly record struct RMCExplosionCreatedEvent(
    MapCoordinates Epicenter,
    ProtoId<RMCExplosionParticleProfilePrototype> Profile,
    int Radius,
    IEnumerable<ExplosionGridTileFlood> Grids,
    RMCExplosionDirectionalVisual? Directional);
