using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Weapons.Range.Effects.Events;
using Robust.Shared.Network;

namespace Content.Shared._RMC14.Weapons.Range.Effects;

/// <summary>
/// Replaces a weapon's default flash when its muzzle particles can play.
/// </summary>
public sealed class RMCMuzzleParticleSystem : EntitySystem
{
    [Dependency] private readonly INetManager _net = null!;
    [Dependency] private readonly RMCSharedParticleSystem _particles = null!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RMCParticleOnMuzzleComponent, GunMuzzleFlashRenderEvent>(OnMuzzleFlash);
    }

    private void OnMuzzleFlash(Entity<RMCParticleOnMuzzleComponent> weapon, ref GunMuzzleFlashRenderEvent args)
    {
        if (_net.IsServer || args.Handled)
            return;

        args.Handled = _particles.TryPlayLocal(weapon.Comp.Effect, args.Position, args.Direction);
    }
}
