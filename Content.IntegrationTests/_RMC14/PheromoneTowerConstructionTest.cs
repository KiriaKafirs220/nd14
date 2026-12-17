using Content.Shared._RMC14.Xenonids.Hive;
using Content.Shared._RMC14.Xenonids.Pheromones;
using Content.Shared._RMC14.Xenonids.Weeds;
using Content.Shared.Interaction;
using Robust.Shared.GameObjects;
using Robust.Shared.Maths;

namespace Content.IntegrationTests._RMC14;

[TestFixture]
public sealed class PheromoneTowerConstructionTest
{
    [Test]
    public async Task CompletingBlueprintSpawnsAnActivePheromoneTower()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entities = server.EntMan;
        var map = await pair.CreateTestMap();
        var mapSystem = server.System<SharedMapSystem>();
        var hiveSystem = server.System<SharedXenoHiveSystem>();
        var weedsSystem = server.System<SharedXenoWeedsSystem>();
        EntityUid blueprint = default;
        EntityUid hive = default;

        await server.WaitAssertion(() =>
        {
            var clusterTile = new Vector2i(1, 0);
            mapSystem.SetTile(map.Grid.Owner, map.Grid.Comp, clusterTile, map.Tile.Tile);
            var clusterCoordinates = mapSystem.GridTileToLocal(map.Grid.Owner, map.Grid.Comp, clusterTile);
            hive = entities.Spawn("CMXenoHive");
            var cluster = entities.SpawnAttachedTo("HiveClusterXeno", clusterCoordinates);
            hiveSystem.SetHive(cluster, hive);
            var weeds = entities.SpawnAttachedTo("XenoHiveWeedsCluster", map.GridCoords);
            weedsSystem.AssignSource(weeds, cluster);
            var drone = entities.SpawnAttachedTo("CMXenoDrone", map.GridCoords);
            hiveSystem.SetHive(drone, hive);
            blueprint = entities.SpawnAttachedTo("HivePheromoneTowerXenoConstructionNode", map.GridCoords);
            hiveSystem.SetHive(blueprint, hive);
            entities.EventBus.RaiseLocalEvent(blueprint, new ActivateInWorldEvent(drone, blueprint, true));
        });

        await pair.RunSeconds(4);

        await server.WaitAssertion(() =>
        {
            Assert.That(entities.EntityExists(blueprint), Is.False, "The finished blueprint should be replaced.");
            var towers = entities.EntityQueryEnumerator<XenoPheromoneTowerComponent>();
            Assert.That(towers.MoveNext(out var tower, out _), Is.True, "Construction should spawn the tower.");
            Assert.That(hiveSystem.GetHive(tower)?.Owner, Is.EqualTo(hive));
            Assert.That(entities.HasComponent<XenoActivePheromonesComponent>(tower), Is.True);
        });

        await pair.CleanReturnAsync();
    }
}
