namespace Engine.Core.Settings
{
    public interface ISettingsManager
    {
        IReadOnlyList<SettingsValidationResult> ValidationResults { get; }
        SettingsSerializerOptions SerializerOptions { get; }

        internal void Initialize(string settingsPath);
        internal void Shutdown();

        void RegisterSection<TSection>() where TSection : ISettingsSection, new();
        bool Contains<TSettings>() where TSettings : Settings;
        TSettings Get<TSettings>() where TSettings : Settings;
        bool TryGet<TSettings>(out TSettings? settings) where TSettings : Settings;
        Task Serialize();
        Task Deserialize();
        void SetOverrides(string key, Settings settings);
        TSection GetSection<TSection>() where TSection : ISettingsSection;
        bool TryGetSection<TSection>(out TSection? section) where TSection : ISettingsSection;
    }
}
