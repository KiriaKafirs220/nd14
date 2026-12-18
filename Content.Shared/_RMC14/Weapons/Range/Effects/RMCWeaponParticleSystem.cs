using System.Numerics;
using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Weapons.Ordnance.Events;
using Content.Shared._RMC14.Weapons.Range.Effects.Events;
using Robust.Shared.Network;

namespace Content.Shared._RMC14.Weapons.Range.Effects;

/// <summary>
/// Plays effects for configured weapon discharges and laser beams.
/// </summary>
public sealed class RMCWeaponParticleSystem : EntitySystem
{
    [Dependency] private readonly INetManager _net = null!;
    [Dependency] private readonly RMCSharedParticleSystem _particles = null!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RMCParticleOnDischargeComponent, RMCWeaponDischargedEvent>(OnWeaponDischarged);
        SubscribeLocalEvent<RMCParticleOnLaserComponent, RMCLaserFiredEvent>(OnLaserFired);
    }

    private void OnWeaponDischarged(Entity<RMCParticleOnDischargeComponent> weapon, ref RMCWeaponDischargedEvent args)
    {
        if (_net.IsClient)
            return;

        var origin = args.Origin.Offset(args.Direction.ToWorldVec() * weapon.Comp.ForwardOffset);
        _particles.Play(weapon.Comp.Effect, origin, args.Direction);
    }

    private void OnLaserFired(Entity<RMCParticleOnLaserComponent> laser, ref RMCLaserFiredEvent args)
    {
        if (_net.IsClient)
            return;

        var offset = Math.Min(0.48f, Vector2.Distance(args.Origin.Position, args.End.Position) * 0.5f);
        var muzzle = args.Origin.Offset(args.Direction * offset);
        _particles.Play(laser.Comp.Muzzle, muzzle, args.Direction.ToWorldAngle(), laser.Comp.Tint);
        if (!args.Hit)
            return;

        var impact = args.End.Offset(-args.Direction * Math.Min(0.06f, offset));
        _particles.Play(laser.Comp.Impact, impact, (-args.Direction).ToWorldAngle(), laser.Comp.Tint);
    }
}
