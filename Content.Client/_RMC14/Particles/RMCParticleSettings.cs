using Content.Shared._RMC14.Particles;
using Robust.Shared.Configuration;

namespace Content.Client._RMC14.Particles;

/// <summary>
/// Resolves preset and custom particle budgets for both the graphics tab and the simulation.
/// </summary>
internal readonly record struct RMCParticleSettings(int Density, int Limit, int EmitterShare)
{
    internal const int Off = 0;
    internal const int Low = 1;
    internal const int Medium = 2;
    internal const int High = 3;
    internal const int Custom = 4;

    internal const int MinDensity = 1;
    internal const int MaxDensity = 200;
    internal const int MinLimit = 128;
    internal const int MaxLimit = 8192;
    internal const int MaxEmitterShare = 90;

    internal static readonly RMCParticleSettings Default = new(
        RMCParticleCVars.ParticleDensity.DefaultValue,
        RMCParticleCVars.ParticleLimit.DefaultValue,
        RMCParticleCVars.ParticleEmitterShare.DefaultValue);

    internal int EmitterLimit => Limit * EmitterShare / 100;

    internal static int ReadQuality(IConfigurationManager config)
    {
        var quality = config.GetCVar(RMCParticleCVars.ParticleQuality);
        return quality == Custom ? Custom : int.Clamp(quality, Off, High);
    }

    internal static RMCParticleSettings ReadCustom(IConfigurationManager config) =>
        new(int.Clamp(config.GetCVar(RMCParticleCVars.ParticleDensity), MinDensity, MaxDensity),
            int.Clamp(config.GetCVar(RMCParticleCVars.ParticleLimit), MinLimit, MaxLimit),
            int.Clamp(config.GetCVar(RMCParticleCVars.ParticleEmitterShare), 0, MaxEmitterShare));

    internal RMCParticleSettings Resolve(int quality) => quality switch
    {
        <= Off => default,
        Low => new(25, 768, 50),
        Medium => new(50, 2048, 50),
        Custom => this,
        _ => Default,
    };
}
