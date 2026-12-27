using System.Text.Json;

namespace Engine.Core.Settings
{
    public abstract class SettingsSection<TSettings> : ISettingsSection where TSettings : Settings
    {
        public abstract string Key { get; }

        private TSettings? _settings;
        public TSettings Settings => _settings ?? throw new InvalidOperationException("Section has not been initialized.");
        Settings ISettingsSection.Settings => Settings;

        private TSettings? _default;
        public TSettings Default => _default ?? throw new InvalidOperationException("Section has not been initialized.");
        Settings ISettingsSection.Default => Default;

        public bool ShouldSerialize
        {
            get
            {
                // Check if any settings definitions must be serialized
                foreach (SettingDefinition setting in Settings.SettingDefinitions.Values)
                {
                    if (setting.SerializeDefault == false && Equals(Settings[setting.Name], Default[setting.Name]))
                    {
                        continue;
                    }

                    if (setting.NullBehavior != SettingNullBehavior.Include && Settings[setting.Name] is null)
                    {
                        continue;
                    }

                    return true;
                }

                // Check if there are any unregistered properties that should be preserved
                foreach ((string name, JsonElement value) in Settings.UnknownProperties)
                {
                    if (Settings.SettingDefinitions.Values.Any(definition => definition.SerializationName == name))
                    {
                        return true;
                    }
                }

                // Otherwise, no
                return false;
            }
        }

        void ISettingsSection.Initialize() => Initialize();
        internal void Initialize()
        {
            if (_settings is not null)
            {
                throw new InvalidOperationException("Section already initialized");
            }

            _default = CreateDefault();
            _settings = CreateSettings();
            _settings.CopyFrom(_default);
        }

        protected abstract TSettings CreateDefault();
        protected virtual TSettings CreateSettings() => Activator.CreateInstance<TSettings>()!;

        IEnumerable<SettingsValidationResult> ISettingsSection.Validate() => Validate(Settings);
        public abstract IEnumerable<SettingsValidationResult> Validate(TSettings settings);

        IEnumerable<SettingsValidationResult> ISettingsSection.ValidateSettings(Settings settings)
        {
            if (settings is not TSettings typed)
            {
                throw new ArgumentException($"Expected {typeof(TSettings).Name}.");
            }

            return Validate(typed);
        }

        void ISettingsSection.Reset()
        {
            Settings.CopyFrom(Default);
        }
    }
}
