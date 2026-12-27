using System.Reflection;

using Engine.Core.Platform;

namespace Engine.Core.Services
{
    /// <summary>Holds info regarding the service's requirements and registration details.</summary>
    public sealed class ServiceRegistrationInfo
    {
        public Type ServiceType { get; }
        public Type InterfaceType { get; }
        public Assembly SourceAssembly { get; }

        public int Weight { get; }
        public int Priority { get; }
        public ServiceFailureBehavior FailureBehavior { get; }

        public RuntimePlatform RuntimePlatform { get; }
        public GraphicsAPI? GraphicsAPI { get; }
        public bool RequiresGraphics = false;
        public bool RequiresServer = false;
        public (Version Min, Version? Max) EngineVersion { get; }

        public IReadOnlyList<Type> Dependencies { get; }

        public ServiceRegistrationInfo(
            Type serviceType,
            Type implementationType,
            Assembly sourceAssembly,
            int weight,
            int priority,
            ServiceFailureBehavior failureBehavior,
            RuntimePlatform targetPlatforms,
            GraphicsAPI? graphicsBackend,
            bool requiresGraphics,
            bool requiresServer,
            (Version, Version?) engineVersion,
            IReadOnlyList<Type> dependencies)
        {
            ServiceType = serviceType;
            InterfaceType = implementationType;
            SourceAssembly = sourceAssembly;
            Weight = weight;
            Priority = priority;
            FailureBehavior = failureBehavior;
            RuntimePlatform = targetPlatforms;
            GraphicsAPI = graphicsBackend;
            RequiresGraphics = requiresGraphics;
            RequiresServer = requiresServer;
            EngineVersion = engineVersion;
            Dependencies = new List<Type>(dependencies);
        }
    }
}
