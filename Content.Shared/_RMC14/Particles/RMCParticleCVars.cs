using Robust.Shared;
using Robust.Shared.Configuration;

namespace Content.Shared._RMC14.Particles;

[CVarDefs]
public sealed class RMCParticleCVars : CVars
{
    /// <summary>
    /// Selects the client particle preset. Values 0 through 3 retain the original presets and 4 uses custom values.
    /// </summary>
    public static readonly CVarDef<int> ParticleQuality =
        CVarDef.Create("rmc.graphics.particle_quality", 3, CVar.ARCHIVE | CVar.CLIENTONLY);

    /// <summary>
    /// Scales particle burst counts and stream rates as a percentage of full quality.
    /// </summary>
    public static readonly CVarDef<int> ParticleDensity =
        CVarDef.Create("rmc.graphics.particle_density", 100, CVar.ARCHIVE | CVar.CLIENTONLY);

    /// <summary>
    /// Limits the total number of live particles in the custom preset.
    /// </summary>
    public static readonly CVarDef<int> ParticleLimit =
        CVarDef.Create("rmc.graphics.particle_limit", 4096, CVar.ARCHIVE | CVar.CLIENTONLY);

    /// <summary>
    /// Maximum percentage of the custom particle limit available to attached emitters.
    /// </summary>
    public static readonly CVarDef<int> ParticleEmitterShare =
        CVarDef.Create("rmc.graphics.particle_emitter_share", 50, CVar.ARCHIVE | CVar.CLIENTONLY);
}
