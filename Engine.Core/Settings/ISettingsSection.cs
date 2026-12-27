namespace Engine.Core.Settings
{
    public interface ISettingsSection
    {
        string Key { get; }
        /// <summary>Live settings instance</summary>
        Settings Settings { get; }
        /// <summary>Baseline default to reset to</summary>
        Settings Default { get; }

        /// <summary>Whether this section should be serialized or not</summary>
        bool ShouldSerialize { get; }

        void Initialize();
        void Reset();

        IEnumerable<SettingsValidationResult> Validate();
        IEnumerable<SettingsValidationResult> ValidateSettings(Settings settings);
    }
}
