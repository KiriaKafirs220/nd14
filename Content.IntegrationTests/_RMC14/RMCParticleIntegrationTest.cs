using Content.Server.Light.EntitySystems;
using Content.Shared.Light.Components;
using Content.Shared._RMC14.Explosion;
using Content.Shared._RMC14.Particles.Components;
using Content.Shared.IgnitionSource;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests._RMC14;

public sealed class RMCParticleIntegrationTest
{
    [Test]
    public async Task ExplosionProfileUsesTheConfiguredSurface()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { NoLoadTestPrototypes = true });
        await pair.Client.WaitAssertion(() =>
        {
            var profile = pair.Client.ProtoMan.Index<RMCExplosionParticleProfilePrototype>("RMCExplosionParticles");
            Assert.That(profile.Surfaces[RMCExplosionSurface.Dust].Wave?.Id, Is.EqualTo("RMCParticleBlastWave"));
            Assert.That(profile.Surfaces[RMCExplosionSurface.Water].Wave?.Id, Is.EqualTo("RMCParticleBlastWaterWave"));
        });
        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task FlareIgnitionStartsAndStopsItsEmitter()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { NoLoadTestPrototypes = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();

        await server.WaitAssertion(() =>
        {
            var flare = server.EntMan.SpawnEntity("CMFlare", map.GridCoords);
            var light = server.EntMan.GetComponent<ExpendableLightComponent>(flare);
            Assert.That(server.System<ExpendableLightSystem>().TryActivate((flare, light)), Is.True);

            var emitter = server.EntMan.GetComponent<RMCParticleEmitterComponent>(flare);
            Assert.That(emitter.Enabled, Is.True);
            Assert.That(emitter.Effect.Id, Is.EqualTo("RMCParticleFlare"));

            var extinguish = new IgnitionEvent(false);
            server.EntMan.EventBus.RaiseLocalEvent(flare, ref extinguish);
            Assert.That(emitter.Enabled, Is.False);
        });

        await server.WaitPost(() => server.EntMan.DeleteEntity(map.MapUid));
        await pair.CleanReturnAsync();
    }
}
