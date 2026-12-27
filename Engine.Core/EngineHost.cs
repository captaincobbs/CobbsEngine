using Engine.Core.Services;
using Engine.Core.Settings;

using Semver;

namespace Engine.Core
{
    public sealed class EngineHost : IDisposable
    {
        public required EngineEnvironment Environment { get; init; }

        internal ServiceManager Services { get; init; }
        public ISettingsManager Settings { get; init; }

        public required bool IsPortable { get; init; }

        public string? GameName { get; private set; } = null;

        internal EngineHost()
        {
            Services = new ServiceManager();
            Settings = new SettingsManager();
        }

        public async Task InitializeAsync(string gameName, SemVersion version, CancellationToken cancellation)
        {
            GameName = gameName;

            GamePaths.Initialize(gameName, IsPortable);

            await InitializeSettings();
            InitializeDiagnostics(gameName, version);

            Diagnostics.Message("Message");
            Diagnostics.Warning("Warning");
            Diagnostics.Error("Error");
            Diagnostics.Exception(new Exception(), "Exception");
            Diagnostics.Assert(false, "Assert");
            Diagnostics.Debug("Debug");

            Services.ScanAssemblies(AppDomain.CurrentDomain.GetAssemblies());
            await Settings.Deserialize();
            Diagnostics.Message($"Engine host initialized");
        }

        public void Dispose()
        {
            Services.ShutdownAsync().GetAwaiter().GetResult();
            Settings.Shutdown();
        }

        private async Task InitializeSettings()
        {
            Settings.Initialize(GamePaths.GetSettingsPath());
            Settings.RegisterSection<DiagnosticsSettingsSection>();
            Settings.RegisterSection<EngineSettingsSection>();
            await Settings.Deserialize();
            Diagnostics.Message("Settings initialized");
        }

        private void InitializeDiagnostics(string gameName, SemVersion version)
        {
            DiagnosticsSettingsSection? settings = Settings.GetSection<DiagnosticsSettingsSection>();
            string folder = GamePaths.GetFolder(EngineFolders.Diagnostics);
            Diagnostics.Initialize(gameName, version, folder, settings, Environment);
            Diagnostics.Message("Diagnostics initialized");
        }
    }
}
