using System.Numerics;
using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Particles.Components;
using Content.Shared._RMC14.Particles.Events;
using Content.Shared._RMC14.Particles.Prototypes;
using Content.Shared.GameTicking;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Shared.Configuration;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Client._RMC14.Particles;

/// <summary>
/// Simulates cosmetic particles on the client and bounds the work done per frame.
/// </summary>
public sealed class RMCParticleSystem : RMCSharedParticleSystem
{
    private const int MaxPendingEffects = 256;
    private const int MaxPendingSecondaryEffects = 384;

    private static readonly ProtoId<ShaderPrototype> Unshaded = "unshaded";

    [Dependency] private readonly IConfigurationManager _configuration = null!;
    [Dependency] private readonly IOverlayManager _overlays = null!;
    [Dependency] private readonly IPrototypeManager _prototypes = null!;
    [Dependency] private readonly IResourceCache _resources = null!;
    [Dependency] private readonly SharedTransformSystem _transform = null!;
    [Dependency] private readonly SpriteSystem _sprites = null!;

    private readonly Random _random = new();
    private readonly List<Particle> _particles = [];
    private readonly List<int>[] _drawBatches = [[], [], [], []];
    private readonly List<PendingEffect> _pending = [];
    private readonly List<PendingEffect> _pendingSecondary = [];
    private readonly Dictionary<SpriteSpecifier.Rsi, IRsiStateLike> _rsiStates = [];
    private readonly Dictionary<ProtoId<RMCParticleEffectPrototype>, EmitterEffect> _emitterEffects = [];

    private int _limit;
    private int _emitterLimit;
    private int _attachedCount;
    private float _density;

    internal RMCParticleViews Views { get; } = new();
    internal bool Enabled => _limit > 0;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        _resources.OnRsiLoaded += OnRsiLoaded;
        _configuration.OnValueChanged(RMCParticleCVars.ParticleDensity, OnSettingsChanged);
        _configuration.OnValueChanged(RMCParticleCVars.ParticleLimit, OnSettingsChanged);
        _configuration.OnValueChanged(RMCParticleCVars.ParticleEmitterShare, OnSettingsChanged);
        _configuration.OnValueChanged(RMCParticleCVars.ParticleQuality, OnSettingsChanged, invokeImmediately: true);
        _overlays.AddOverlay(new RMCParticleOverlay(this, _prototypes.Index(Unshaded).Instance()));

        SubscribeLocalEvent<PrototypesReloadedEventArgs>(OnPrototypesReloaded);
        SubscribeNetworkEvent<RoundRestartCleanupEvent>(OnRoundRestart);
        SubscribeNetworkEvent<RMCParticleBurstEvent>(OnParticleBurst);
    }

    /// <inheritdoc/>
    public override void Shutdown()
    {
        _resources.OnRsiLoaded -= OnRsiLoaded;
        _configuration.UnsubValueChanged(RMCParticleCVars.ParticleDensity, OnSettingsChanged);
        _configuration.UnsubValueChanged(RMCParticleCVars.ParticleLimit, OnSettingsChanged);
        _configuration.UnsubValueChanged(RMCParticleCVars.ParticleEmitterShare, OnSettingsChanged);
        _configuration.UnsubValueChanged(RMCParticleCVars.ParticleQuality, OnSettingsChanged);
        _overlays.RemoveOverlay<RMCParticleOverlay>();

        Clear();
        _rsiStates.Clear();
        _emitterEffects.Clear();

        base.Shutdown();
    }

    /// <inheritdoc/>
    public override void FrameUpdate(float frameTime)
    {
        if (_limit == 0)
            return;

        ClearDrawBatches();
        var alive = 0;
        for (var i = 0; i < _particles.Count; i++)
        {
            var particle = _particles[i];
            particle.Age += frameTime;

            if (particle.Age >= particle.Lifetime)
            {
                if (particle.Attached)
                    _attachedCount--;

                continue;
            }

            particle.Velocity += particle.Layer.Acceleration * frameTime;
            particle.Velocity *= float.Exp(-float.Max(0f, particle.Layer.Drag) * frameTime);
            particle.Position += particle.Velocity * frameTime;

            IndexParticle(alive, particle.Layer);
            _particles[alive++] = particle;
        }

        _particles.RemoveRange(alive, _particles.Count - alive);
        UpdatePending(_pending, frameTime);
        UpdatePending(_pendingSecondary, frameTime);
        UpdateEmitters(frameTime);
        Views.Clear();
    }

    internal Particle GetParticle(int index) => _particles[index];

    internal IReadOnlyList<int> GetDrawBatch(bool belowEntities, bool unshaded) =>
        _drawBatches[GetBatchIndex(belowEntities, unshaded)];

    private static int GetBatchIndex(bool belowEntities, bool unshaded) =>
        (belowEntities ? 2 : 0) + (unshaded ? 1 : 0);

    private void IndexParticle(int index, RMCParticleLayer layer) =>
        _drawBatches[GetBatchIndex(layer.BelowEntities, layer.Unshaded)].Add(index);

    private void ClearDrawBatches()
    {
        foreach (var batch in _drawBatches)
        {
            batch.Clear();
        }
    }

    private void OnRsiLoaded(RsiLoadedEventArgs args) =>
        _rsiStates.Clear();

    private void OnPrototypesReloaded(PrototypesReloadedEventArgs args)
    {
        if (!args.WasModified<RMCParticleEffectPrototype>())
            return;

        _rsiStates.Clear();
        _emitterEffects.Clear();
    }

    private void OnRoundRestart(RoundRestartCleanupEvent ev) =>
        Clear();

    private void OnParticleBurst(RMCParticleBurstEvent message)
    {
        var burst = message.Burst;
        if (message.Origin is { } origin)
        {
            if (!TryGetEntity(origin, out var entity) || !TryComp<TransformComponent>(entity, out var transform) ||
                transform.MapID != burst.Position.MapId)
                return;

            burst = burst with { Position = _transform.GetMapCoordinates(transform) };
        }

        PlayLocal(burst);
    }

    protected override void PlayLocal(in RMCParticleBurst burst) =>
        TryPlayLocal(burst, 0f, _pending, MaxPendingEffects);

    /// <inheritdoc/>
    public override bool TryPlayLocal(
        ProtoId<RMCParticleEffectPrototype> effect,
        MapCoordinates position,
        Angle direction)
    {
        if (_particles.Count >= _limit || position.MapId == MapId.Nullspace)
            return false;

        var burst = new RMCParticleBurst(effect, position, direction, Color.White, 1f);
        return TryPlayLocal(burst, 0f, _pending, MaxPendingEffects);
    }

    /// <summary>
    /// Schedules a secondary effect with a separate queue budget.
    /// </summary>
    internal void PlaySecondary(
        ProtoId<RMCParticleEffectPrototype> effect,
        MapCoordinates position,
        Angle direction,
        float intensity,
        float delay)
    {
        var burst = new RMCParticleBurst(effect, position, direction, Color.White, intensity);
        TryPlayLocal(burst, -delay, _pendingSecondary, MaxPendingSecondaryEffects);
    }

    private bool TryPlayLocal(in RMCParticleBurst burst, float age, List<PendingEffect> queue, int limit)
    {
        if (_limit == 0 || !_prototypes.TryIndex(burst.Effect, out var effect))
            return false;

        var previousCount = _particles.Count;
        var position = burst.Position;

        var duration = Emit(effect,
            position,
            position.Position,
            burst.Direction,
            burst.Tint,
            burst.Intensity,
            age - 1f,
            age,
            false);

        if (duration <= age || queue.Count >= limit)
            return _particles.Count > previousCount;

        queue.Add(new PendingEffect(burst, effect, duration) { Age = age });
        return true;
    }

    private void UpdatePending(List<PendingEffect> queue, float frameTime)
    {
        for (var i = queue.Count - 1; i >= 0; i--)
        {
            var pending = queue[i];
            var burst = pending.Burst;
            var nextAge = pending.Age + frameTime;

            Emit(pending.Effect,
                burst.Position,
                burst.Position.Position,
                burst.Direction,
                burst.Tint,
                burst.Intensity,
                pending.Age,
                nextAge,
                false);

            if (nextAge >= pending.Duration)
            {
                queue.RemoveAt(i);
                continue;
            }

            pending.Age = nextAge;
            queue[i] = pending;
        }
    }

    private void UpdateEmitters(float frameTime)
    {
        var emitters = EntityQueryEnumerator<RMCParticleEmitterComponent, TransformComponent>();
        while (emitters.MoveNext(out var uid, out var emitter, out var transform))
        {
            if (!emitter.Enabled || transform.MapID == MapId.Nullspace)
            {
                emitter.PlayingEffect = null;
                continue;
            }

            if (!_emitterEffects.TryGetValue(emitter.Effect, out var effect))
            {
                if (!_prototypes.TryIndex(emitter.Effect, out var prototype))
                {
                    emitter.PlayingEffect = null;
                    continue;
                }

                effect = new EmitterEffect(prototype, RMCParticleViews.GetEmitterReach(prototype));
                _emitterEffects.Add(emitter.Effect, effect);
            }

            var (origin, rotation) = _transform.GetWorldPositionRotation(transform);
            var position = new MapCoordinates(origin, transform.MapID);
            var starting = emitter.PlayingEffect != emitter.Effect || emitter.PreviousPosition.MapId != position.MapId;
            var previousPosition = starting ? position.Position : emitter.PreviousPosition.Position;
            var from = starting ? -1f : emitter.Age;
            var to = (starting ? 0f : emitter.Age) + frameTime;

            // Keep the stream clock and trail origin current even when no particles can be emitted.
            emitter.PlayingEffect = emitter.Effect;
            emitter.PreviousPosition = position;
            emitter.Age = to;

            if (_attachedCount >= _emitterLimit || _particles.Count >= _limit || !Views.CanEmit(position, effect.Reach))
                continue;

            var gap = effect.Prototype.MaxTrailGap;
            if (Vector2.DistanceSquared(previousPosition, origin) > gap * gap)
                previousPosition = origin;

            var tint = emitter.UseLightColor && TryComp<PointLightComponent>(uid, out var light)
                ? emitter.Tint * Color.InterpolateBetween(light.Color, Color.White, 0.35f)
                : emitter.Tint;

            Emit(effect.Prototype, position, previousPosition, rotation, tint, 1f, from, to, true);
        }
    }

    private float Emit(
        RMCParticleEffectPrototype effect,
        MapCoordinates position,
        Vector2 previousPosition,
        Angle direction,
        Color tint,
        float intensity,
        float from,
        float to,
        bool attached)
    {
        var remaining = _limit - _particles.Count;

        if (attached)
            remaining = int.Min(remaining, _emitterLimit - _attachedCount);

        var lastEmission = 0f;
        foreach (var layer in effect.Layers)
        {
            var delay = float.Max(0f, layer.Delay);
            var end = delay + float.Max(0f, layer.Duration);

            lastEmission = float.Max(lastEmission, end);

            if (to < delay || remaining <= 0)
                continue;

            var amount = layer.Count * (layer.ScaleWithIntensity ? 1f : intensity);
            var burst = from < delay && amount > 0f
                ? int.Max(1, (int) float.Round(float.Min(_limit, amount * _density)))
                : 0;

            var streamEnd = attached && layer.Duration <= 0f ? to : float.Min(to, end);
            var rate = float.Clamp(layer.Rate * intensity * _density, 0f, _limit);
            var stream = float.Floor(float.Max(0f, streamEnd - delay) * rate) -
                         float.Floor(float.Max(0f, from - delay) * rate);

            var count = (int) float.Clamp(burst + stream, 0f, remaining);
            if (count == 0)
                continue;

            remaining -= count;

            var travel = layer.EmissionTravel == Vector2.Zero
                ? Vector2.Zero
                : direction.RotateVec(layer.EmissionTravel);

            for (var i = 0; i < count; i++)
            {
                var fraction = (i + 1f) / count;
                var origin = Vector2.Lerp(previousPosition, position.Position, fraction);

                if (travel != Vector2.Zero && layer.Duration > 0f && i >= burst)
                {
                    var start = float.Max(from, delay);
                    var time = start + (streamEnd - start) * (i - burst + 1f) / (count - burst);

                    origin += travel * float.Clamp((time - delay) / layer.Duration, 0f, 1f);
                }

                AddParticle(layer, new MapCoordinates(origin, position.MapId), direction, tint, intensity, attached);
            }
        }

        return lastEmission;
    }

    private void AddParticle(
        RMCParticleLayer layer,
        MapCoordinates origin,
        Angle direction,
        Color tint,
        float intensity,
        bool attached)
    {
        var heading = direction + Angle.FromDegrees(Vary(layer.EmissionAngle, layer.Spread / 2f));
        var offset = direction.RotateVec(layer.Offset);

        if (layer.Radius > 0f)
        {
            var azimuth = Angle.FromDegrees(_random.NextSingle() * 360f);
            offset += azimuth.ToWorldVec() * (MathF.Sqrt(_random.NextSingle()) * layer.Radius);
        }

        var velocity = heading.ToWorldVec() * Vary(layer.Speed, layer.SpeedVariation);
        var lifetime = float.Max(0.01f, Vary(layer.Lifetime, layer.LifetimeVariation));
        var scale = float.Max(0f, Vary(1f, layer.SizeVariation));
        var rotation = Angle.FromDegrees(Vary(layer.RotationOffset, layer.RotationVariation));
        var sprite = layer.Sprites.Count == 0 ? null : GetSprite(layer.Sprites[_random.Next(layer.Sprites.Count)]);

        _particles.Add(new Particle
        {
            Layer = layer,
            Map = origin.MapId,
            Position = origin.Position + offset,
            Velocity = velocity,
            Lifetime = lifetime,
            Scale = layer.ScaleWithIntensity ? scale * float.Sqrt(intensity) : scale,
            Rotation = (layer.FaceTravel ? heading : direction) + rotation,
            Tint = layer.ApplyTint ? tint : Color.White,
            Sprite = sprite,
            Attached = attached,
        });
        IndexParticle(_particles.Count - 1, layer);

        if (attached)
            _attachedCount++;
    }

    private IRsiStateLike GetSprite(SpriteSpecifier sprite)
    {
        if (sprite is not SpriteSpecifier.Rsi rsi)
            return _sprites.RsiStateLike(sprite);

        if (_rsiStates.TryGetValue(rsi, out var state))
            return state;

        state = _sprites.RsiStateLike(rsi);
        _rsiStates[rsi] = state;

        return state;
    }

    private float Vary(float value, float variation) =>
        value + (_random.NextSingle() * 2f - 1f) * variation;

    private void OnSettingsChanged(int _)
    {
        var quality = RMCParticleSettings.ReadQuality(_configuration);
        var settings = RMCParticleSettings.ReadCustom(_configuration).Resolve(quality);
        _density = settings.Density / 100f;
        _limit = settings.Limit;
        _emitterLimit = settings.EmitterLimit;

        if (_limit == 0)
        {
            Clear();
            return;
        }

        TrimParticles();
    }

    private void TrimParticles()
    {
        var count = _particles.Count;
        if (count <= _limit && _attachedCount <= _emitterLimit)
            return;

        var first = count;

        _attachedCount = 0;

        for (var i = count - 1; i >= 0 && count - first < _limit; i--)
        {
            var particle = _particles[i];
            if (particle.Attached)
            {
                if (_attachedCount >= _emitterLimit)
                    continue;

                _attachedCount++;
            }

            _particles[--first] = particle;
        }

        _particles.RemoveRange(0, first);
        ClearDrawBatches();
        for (var i = 0; i < _particles.Count; i++)
        {
            IndexParticle(i, _particles[i].Layer);
        }
    }

    private void Clear()
    {
        _particles.Clear();
        ClearDrawBatches();
        Views.Clear();
        _pending.Clear();
        _pendingSecondary.Clear();
        _attachedCount = 0;

        var emitters = AllEntityQuery<RMCParticleEmitterComponent>();
        while (emitters.MoveNext(out _, out var emitter))
            emitter.PlayingEffect = null;
    }

    private readonly record struct EmitterEffect(RMCParticleEffectPrototype Prototype, float Reach);
}
