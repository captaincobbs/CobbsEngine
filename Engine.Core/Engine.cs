using System.Reflection;

using Engine.Core.Platform;
using Engine.Core.Settings;

namespace Engine.Core
{
    public static class Engine
    {
        public static Version Version { get; }

        static Engine()
        {
            Version = Assembly.GetExecutingAssembly().GetName().Version ?? new Version("0.0.0.0");
        }

        public static EngineHost CreateHost(string[] args, EnginePlatformInfo platformInfo)
        {
            (RuntimePlatform RuntimePlatform, GraphicsAPI GraphicsAPI, Version EngineVersion) = platformInfo;
            ArgumentNullException.ThrowIfNull(args);

            LaunchArgumentHandlerResults parsedArgs = new EngineLaunchArgumentHandler().Handle(UnclaimedLaunchArguments.Parse(args));
            EngineSettings engineSettings = ((DynamicSettings)parsedArgs.Overrides!).CreateFrom<EngineSettings>();

            EngineEnvironment environment = new(RuntimePlatform, GraphicsAPI, EngineVersion, engineSettings.IsServer, engineSettings.DetailedLogging);
            return new EngineHost()
            {
                Environment = environment,
                IsPortable = engineSettings.Portable,
            };
        }
    }
}
