using Engine.Core.Platform;

namespace Engine.Core
{
    public readonly record struct EnginePlatformInfo(
        RuntimePlatform RuntimePlatform,
        GraphicsAPI GraphicsAPI,
        Version EngineVersion
    );
}
