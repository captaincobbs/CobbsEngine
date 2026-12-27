using Engine.Core.Settings;

namespace Engine.Core
{
    public static class GamePaths
    {
        private static bool _initialized = false;

        private readonly static Dictionary<EngineFolders, string> _paths = [];

        public static void Initialize(string gameName, bool isPortable)
        {
            if (_initialized)
            {
                throw new InvalidOperationException($"Cannot initialize EnginePaths twice");
            }

            _paths[EngineFolders.Executable] = AppDomain.CurrentDomain.BaseDirectory;
            _paths[EngineFolders.UserData] = isPortable ? _paths[EngineFolders.Executable] : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), gameName);
            _paths[EngineFolders.Diagnostics] = Path.Combine(_paths[EngineFolders.UserData], "diagnostics");

            foreach (string path in _paths.Values)
            {
                Directory.CreateDirectory(path);
            }

            _initialized = true;
        }

        internal static void Clear()
        {
            if (_initialized)
            {
                return;
            }

            _paths.Clear();
            _initialized = false;
        }

        public static string GetFolder(EngineFolders folder) => _paths[folder];

        public static string GetSavePath(int profile, string saveName, bool modded)
        {
            string moddedFolder = modded ? "modded" : string.Empty;
            return Path.Combine(GetFolder(EngineFolders.UserData), GetProfileFolder(profile), moddedFolder, saveName);
        }

        public static string GetSettingsPath()
        {
            return Path.Combine(GetFolder(EngineFolders.UserData), SettingsManager.FileName);
        }

        private static string GetProfileFolder(int profile) => "profile " + profile;
    }

    public enum EngineFolders
    {
        Executable,
        UserData,
        Diagnostics,
    }

    public enum EnginePath
    {
        Settings,
        Saves
    }
}
