using Content.Shared._RMC14.Particles;
using Content.Shared._RMC14.Particles.Prototypes;

namespace Content.Client._RMC14.Particles;

public struct PendingEffect(RMCParticleBurst burst, RMCParticleEffectPrototype effect, float duration)
{
    public readonly RMCParticleBurst Burst = burst;
    public readonly RMCParticleEffectPrototype Effect = effect;
    public readonly float Duration = duration;
    public float Age;
}
