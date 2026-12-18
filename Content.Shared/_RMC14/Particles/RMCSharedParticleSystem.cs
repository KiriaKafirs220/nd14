using Content.Shared._RMC14.Particles.Components;
using Content.Shared._RMC14.Particles.Events;
using Content.Shared._RMC14.Particles.Prototypes;
using Robust.Shared.Map;
using Robust.Shared.Network;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Shared._RMC14.Particles;

/// <summary>
/// Provides transient particle effects and controls replicated entity emitters.
/// </summary>
public abstract class RMCSharedParticleSystem : EntitySystem
{
    [Dependency] private readonly INetManager _net = null!;
    [Dependency] private readonly SharedTransformSystem _transform = null!;

    /// <summary>
    /// Plays an effect near the given position on the server, or locally when called on the client.
    /// </summary>
    public void Play(
        ProtoId<RMCParticleEffectPrototype> effect,
        EntityCoordinates position,
        Angle direction = default,
        Color? tint = null,
        float intensity = 1f) =>
        Play(effect, _transform.ToMapCoordinates(position), direction, tint, intensity);

    /// <summary>
    /// Plays an effect near the given position on the server, or locally when called on the client.
    /// </summary>
    public void Play(
        ProtoId<RMCParticleEffectPrototype> effect,
        MapCoordinates position,
        Angle direction = default,
        Color? tint = null,
        float intensity = 1f) =>
        Play(effect, position, direction, tint, intensity, null);

    /// <summary>
    /// Plays a burst from the entity's current position as seen by each receiving client.
    /// </summary>
    public void PlayAtEntity(ProtoId<RMCParticleEffectPrototype> effect, EntityUid origin, Angle direction) =>
        Play(effect, _transform.GetMapCoordinates(origin), direction, null, 1f, GetNetEntity(origin));

    private void Play(
        ProtoId<RMCParticleEffectPrototype> effect,
        MapCoordinates position,
        Angle direction,
        Color? tint,
        float intensity,
        NetEntity? origin)
    {
        if (position.MapId == MapId.Nullspace || !float.IsFinite(intensity) || intensity <= 0f)
            return;

        var burst = new RMCParticleBurst(
            effect,
            position,
            direction,
            tint ?? Color.White,
            float.Min(8f, intensity));

        if (_net.IsServer)
        {
            RaiseNetworkEvent(new RMCParticleBurstEvent(burst, origin), Filter.Pvs(position));
            return;
        }

        PlayLocal(burst);
    }

    /// <summary>
    /// Replaces the effect played by an entity's emitter, or disables it when no effect is supplied.
    /// </summary>
    public void SetEmitter(EntityUid uid, ProtoId<RMCParticleEffectPrototype>? effect)
    {
        if (effect is not { } id)
        {
            if (!TryComp(uid, out RMCParticleEmitterComponent? existing) || !existing.Enabled)
                return;

            existing.Enabled = false;
            Dirty(uid, existing);
            return;
        }

        var emitter = EnsureComp<RMCParticleEmitterComponent>(uid);
        if (emitter.Enabled && emitter.Effect == id)
            return;

        emitter.Enabled = true;
        emitter.Effect = id;
        Dirty(uid, emitter);
    }

    /// <summary>
    /// Tries to start a local effect without sending a network event.
    /// </summary>
    /// <returns>
    /// True if the client emitted or scheduled particles. Always false on the server.
    /// </returns>
    public virtual bool TryPlayLocal(
        ProtoId<RMCParticleEffectPrototype> effect,
        MapCoordinates position,
        Angle direction) => false;

    protected virtual void PlayLocal(in RMCParticleBurst burst)
    {
    }
}
