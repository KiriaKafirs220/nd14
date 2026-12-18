using Content.Client._RMC14.Particles;
using Content.Shared._RMC14.Particles;
using Robust.Shared.Configuration;

namespace Content.Client.Options.UI.Tabs;

public sealed partial class GraphicsTab
{

    private sealed class ParticleOption : BaseOption
    {
        private const int LimitStep = 128;

        private readonly GraphicsTab _tab;
        private readonly IConfigurationManager _config;
        private RMCParticleSettings _custom;

        private int Quality => _tab.ParticleQuality.Button.SelectedId;

        internal ParticleOption(GraphicsTab tab) : base(tab.Control)
        {
            _tab = tab;
            _config = tab._cfg;
            var button = tab.ParticleQuality.Button;
            button.AddItem(Loc.GetString("nd-ui-options-graphics-particles-off"), RMCParticleSettings.Off);
            button.AddItem(Loc.GetString("nd-ui-options-graphics-particles-low"), RMCParticleSettings.Low);
            button.AddItem(Loc.GetString("nd-ui-options-graphics-particles-medium"), RMCParticleSettings.Medium);
            button.AddItem(Loc.GetString("nd-ui-options-graphics-particles-high"), RMCParticleSettings.High);
            button.AddItem(Loc.GetString("nd-ui-options-graphics-particles-custom"), RMCParticleSettings.Custom);
            button.OnItemSelected += args =>
            {
                SelectQuality(args.Id);
                ValueChanged();
            };

            BindSlider(tab.ParticleDensity, RMCParticleSettings.MinDensity, RMCParticleSettings.MaxDensity);
            BindSlider(tab.ParticleLimit, RMCParticleSettings.MinLimit, RMCParticleSettings.MaxLimit);
            BindSlider(tab.ParticleEmitterShare, 0, RMCParticleSettings.MaxEmitterShare);
        }

        private void BindSlider(OptionSlider option, int min, int max)
        {
            option.Slider.MaxValue = max;
            option.Slider.MinValue = min;
            option.Slider.Rounded = true;
            option.Slider.OnValueChanged += _ =>
            {
                var limit = _tab.ParticleLimit.Slider.Value;
                if (option == _tab.ParticleLimit)
                    limit = float.Round(limit / LimitStep) * LimitStep;

                _custom = new RMCParticleSettings(
                    (int) _tab.ParticleDensity.Slider.Value,
                    (int) limit,
                    (int) _tab.ParticleEmitterShare.Slider.Value);
                SelectQuality(RMCParticleSettings.Custom);
                ValueChanged();
            };
        }

        private void SelectQuality(int quality)
        {
            _tab.ParticleQuality.Button.SelectId(quality);
            _tab.ParticleSliders.Visible = quality != RMCParticleSettings.Off;
            if (quality == RMCParticleSettings.Off)
                return;

            var settings = _custom.Resolve(quality);
            SetSlider(_tab.ParticleDensity, settings.Density, true);
            SetSlider(_tab.ParticleLimit, settings.Limit, false);
            SetSlider(_tab.ParticleEmitterShare, settings.EmitterShare, true);
            _tab.ParticleReserve.Text = Loc.GetString("nd-ui-options-graphics-particle-reserve",
                ("emitters", settings.EmitterLimit), ("reserve", settings.Limit - settings.EmitterLimit));
        }

        private static void SetSlider(OptionSlider option, int value, bool percent)
        {
            option.Slider.SetValueWithoutEvent(value);
            option.ValueLabel.Text = percent
                ? Loc.GetString("ui-options-value-percent", ("value", value / 100f))
                : value.ToString();
        }

        /// <inheritdoc/>
        public override void LoadValue()
        {
            _custom = RMCParticleSettings.ReadCustom(_config);
            SelectQuality(RMCParticleSettings.ReadQuality(_config));
        }

        /// <inheritdoc/>
        public override void SaveValue()
        {
            _config.SetCVar(RMCParticleCVars.ParticleDensity, _custom.Density);
            _config.SetCVar(RMCParticleCVars.ParticleLimit, _custom.Limit);
            _config.SetCVar(RMCParticleCVars.ParticleEmitterShare, _custom.EmitterShare);
            _config.SetCVar(RMCParticleCVars.ParticleQuality, Quality);
        }

        /// <inheritdoc/>
        public override void ResetToDefault()
        {
            _custom = RMCParticleSettings.Default;
            SelectQuality(RMCParticleCVars.ParticleQuality.DefaultValue);
        }

        /// <inheritdoc/>
        public override bool IsModified() =>
            Quality != RMCParticleSettings.ReadQuality(_config) || _custom != RMCParticleSettings.ReadCustom(_config);

        /// <inheritdoc/>
        public override bool IsModifiedFromDefault() =>
            Quality != RMCParticleCVars.ParticleQuality.DefaultValue || _custom != RMCParticleSettings.Default;
    }
}
