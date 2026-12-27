using Engine.Core.Settings.Attributes;

namespace Engine.Core.Settings
{
    internal class EngineSettings : Settings
    {
        [RegisterSetting(nameof(IsServer), serializeDefault: false)]
        public bool IsServer { get; set; }

        [RegisterSetting(nameof(Portable), serializeDefault: true)]
        public bool Portable { get; set; }

        [RegisterSetting(nameof(DetailedLogging), serializeDefault: true)]
        public bool DetailedLogging { get; set; }

        public EngineSettings()
        {
            IsServer = false;
            Portable = false;
#if DEBUG
            DetailedLogging = true;
#else
            DetailedLogging = false;
#endif
        }
    }

    internal class EngineSettingsSection : SettingsSection<EngineSettings>
    {
        public override string Key => "engine";
        protected override EngineSettings CreateDefault() => new();

        public override IEnumerable<SettingsValidationResult> Validate(EngineSettings settings)
        {
            yield break;
        }
    }
}
