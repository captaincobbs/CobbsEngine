using Engine.Core.Platform;

namespace Engine.Core
{
    public readonly record struct EngineEnvironment(
        RuntimePlatform RuntimePlatform,
        GraphicsAPI GraphicsAPI,
        Version EngineVersion,
        bool IsServer,
        bool DetailedLogging
    );
}
