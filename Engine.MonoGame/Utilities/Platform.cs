using System;
using System.Runtime.InteropServices;

using Engine.Core;
using Engine.Core.Platform;

using MonoGame.Framework.Utilities;

namespace Engine.MonoGame
{
    public static class Platform
    {
        public static EnginePlatformInfo GetPlatformInfo() => new(GetRuntimePlatform(), GetGraphicsAPI(), GetEngineVersion());

        private static Version GetEngineVersion() => Core.Engine.Version;

        private static RuntimePlatform GetRuntimePlatform()
        {
            MonoGamePlatform platform = PlatformInfo.MonoGamePlatform;
            return platform switch
            {
                MonoGamePlatform.Android => RuntimePlatform.Android,

                MonoGamePlatform.iOS => RuntimePlatform.iOS,

                MonoGamePlatform.Windows or
                MonoGamePlatform.WindowsDX12 => RuntimePlatform.Windows,

                MonoGamePlatform.WebGL => RuntimePlatform.WebGL,

                MonoGamePlatform.XboxOne => RuntimePlatform.XBox,

                MonoGamePlatform.PlayStation4 or
                MonoGamePlatform.PlayStation5 => RuntimePlatform.PlayStation,

                MonoGamePlatform.NintendoSwitch => RuntimePlatform.NintendoSwitch,
                MonoGamePlatform.NintendoSwitch2 => RuntimePlatform.NintendoSwitch2,

                MonoGamePlatform.DesktopGL or
                MonoGamePlatform.DesktopVK => GetDesktopRuntimePlatform(),

                _ => throw new PlatformNotSupportedException($"Unsupported Platform - (MonoGame Platform: {platform}, OS Description: {RuntimeInformation.OSDescription})."),
            };
        }

        private static RuntimePlatform GetDesktopRuntimePlatform()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return RuntimePlatform.Windows;
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                return RuntimePlatform.Linux;
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                return RuntimePlatform.MacOS;
            }

            throw new PlatformNotSupportedException($"Unsupported Desktop OS - {RuntimeInformation.OSDescription}");
        }

        private static GraphicsAPI GetGraphicsAPI()
        {
            return PlatformInfo.GraphicsBackend switch
            {
                GraphicsBackend.OpenGL => GraphicsAPI.OpenGL,
                GraphicsBackend.DirectX => GraphicsAPI.DirectX,
                GraphicsBackend.DirectX12 => GraphicsAPI.DirectX12,
                GraphicsBackend.Vulkan => GraphicsAPI.Vulkan,
                GraphicsBackend.Metal => GraphicsAPI.Metal,
                _ => throw new PlatformNotSupportedException("GraphicsBackend is not supported")
            };
        }
    }
}
