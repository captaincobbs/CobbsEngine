using System.Reflection;

using Engine.Core.Collections;
using Engine.Core.Platform;
using Engine.Core.Services.Attributes;
using Engine.Core.Types;

namespace Engine.Core.Services
{
    public sealed class ServiceManager
    {
        internal LifecycleState State { get; private set; } = LifecycleState.NotStarted;

        private readonly Dictionary<Type, List<ServiceRegistrationInfo>> _registered = [];
        private readonly List<IService> _initializationOrder = [];
        private readonly Dictionary<Type, IService> _services = [];
        private readonly HashSet<Assembly> _scannedAssemblies = [];

        private EngineEnvironment? _environment;

        internal async Task InitializeAsync(ProgressTracker<ServiceRegistrationInfo> progress, EngineEnvironment environment, CancellationToken cancellation)
        {
            if (State != LifecycleState.NotStarted)
            {
                throw new InvalidOperationException($"Cannot Initialize {nameof(ServiceManager)} since it was already initialized!");
            }

            try
            {
                _environment = environment;

                // Select most qualified services for each interface, sort them into tiers based on depedencies
                Dictionary<Type, ServiceRegistrationInfo> selected = SelectServices();
                DependencyGraph<ServiceRegistrationInfo> dependencyGraph = BuildDependencyGraph(selected);
                List<List<ServiceRegistrationInfo>> tiers = dependencyGraph.CreateTiers();

                // Initialize the tracker tracker with all valid selected services
                foreach (ServiceRegistrationInfo registration in selected.Values)
                {
                    progress.Register(registration, registration.Weight);
                }

                // Initialize services asynchronously by tier
                foreach (List<ServiceRegistrationInfo> tier in tiers)
                {
                    cancellation.ThrowIfCancellationRequested();
                    await InitializeTierAsync(progress, tier, cancellation);
                }

                cancellation.ThrowIfCancellationRequested();
                State = LifecycleState.Ready;
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                await ShutdownAsync();
                State = LifecycleState.Cancelled;
                throw;
            }
            catch
            {
                await ShutdownAsync();
                State = LifecycleState.Failed;
                throw;
            }
        }

        internal async Task ShutdownAsync()
        {
            if (State == LifecycleState.ShutDown || State == LifecycleState.ShuttingDown)
            {
                return;
            }

            List<Exception> exceptions = [];
            if (State != LifecycleState.NotStarted)
            {
                State = LifecycleState.ShuttingDown;

                await Service.HandleShutdownAsync(_initializationOrder, exceptions);
                _initializationOrder.Clear();
                _services.Clear();
            }
            else
            {
                State = LifecycleState.ShuttingDown;
            }

            _registered.Clear();
            _scannedAssemblies.Clear();
            State = LifecycleState.ShutDown;

            if (exceptions.Count > 0)
            {
                throw new AggregateException(exceptions);
            }
        }

        #region Services
        public T? Get<T>() where T : class, IService => _services[typeof(T)] as T;

        public bool TryGet<T>(out T? service) where T : class, IService
        {
            service = _services.TryGetValue(typeof(T), out IService? result) ? result as T : null;
            return service is not null;
        }

        public bool Contains<T>() where T : class, IService => _services.ContainsKey(typeof(T));
        #endregion Services

        #region Registration
        internal void RegisterService(Type serviceType, Type interfaceType, int weight, int priority, ServiceFailureBehavior failureBehavior)
        {
            if (State != LifecycleState.NotStarted)
            {
                throw new InvalidOperationException($"Can only register type to {nameof(ServiceManager)} before it is initialized!");
            }

            ArgumentNullException.ThrowIfNull(serviceType, nameof(serviceType));
            ArgumentNullException.ThrowIfNull(interfaceType, nameof(serviceType));
            ArgumentOutOfRangeException.ThrowIfLessThan(weight, 1, nameof(weight));
            if (!Enum.IsDefined(failureBehavior))
            {
                throw new ArgumentOutOfRangeException(nameof(failureBehavior), failureBehavior, $"{nameof(ServiceFailureBehavior)} value is undefined!");
            }

            // Check that the Interface is valid
            if (!interfaceType.IsInterface)
            {
                throw new ArgumentException($"{interfaceType.FullName} is not a valid service interface.", nameof(interfaceType));
            }

            if (!typeof(IService).IsAssignableFrom(interfaceType))
            {
                throw new ArgumentException($"{interfaceType.FullName} nyst implement {nameof(IService)}.", nameof(interfaceType));
            }

            if (!serviceType.IsSealed || serviceType.IsAbstract || serviceType.IsInterface)
            {
                throw new InvalidOperationException($"{serviceType.FullName} must be a sealed concrete class.");
            }

            if (!interfaceType.IsAssignableFrom(serviceType) || !typeof(Service).IsAssignableFrom(serviceType))
            {
                throw new InvalidOperationException($"{serviceType.FullName} must implement both {interfaceType.FullName} and {nameof(Service)}.");
            }

            List<Type> dependencies = [];
            dependencies = serviceType
                .GetCustomAttributes<DependsOnAttribute>(inherit: false)
                .SelectMany(attribute => attribute.Dependencies)
                .Distinct()
                .ToList();

            foreach (Type dependency in dependencies)
            {
                if (!dependency.IsInterface || !typeof(IService).IsAssignableFrom(dependency))
                {
                    throw new ArgumentException($"Dependency {dependency.FullName} on {serviceType.FullName} must be an {nameof(IService)} interface.", nameof(serviceType));
                }
            }

            bool requiresServer = serviceType.GetCustomAttribute<RequiresServerAttribute>(false) is not null;
            bool requiresGraphics = serviceType.GetCustomAttribute<RequiresGraphicsAttribute>(false) is not null;

            if (requiresServer && requiresGraphics)
            {
                throw new InvalidOperationException($"{serviceType.FullName} cannot require both server mode and not server mode!");
            }

            RuntimePlatform targetPlatform = serviceType.GetCustomAttribute<RuntimePlatformAttribute>(false)?.RuntimePlatform ?? RuntimePlatform.All;
            GraphicsAPI? targetGraphics = serviceType.GetCustomAttribute<GraphicsAPIAttribute>(false)?.GraphicsAPI;
            (Version Min, Version? Max) targetVersion = serviceType.GetCustomAttribute<EngineVersionAttribute>(false)?.Range ?? (Engine.Version, null);

            ServiceRegistrationInfo registrationInfo = new ServiceRegistrationInfo(serviceType, interfaceType, interfaceType.Assembly, weight, priority, failureBehavior, targetPlatform, targetGraphics, requiresServer, requiresGraphics, targetVersion, dependencies);
            RegisterService(registrationInfo);
        }

        internal void RegisterService(ServiceRegistrationInfo registration)
        {
            ArgumentNullException.ThrowIfNull(registration, nameof(registration));

            if (!_registered.TryGetValue(registration.InterfaceType, out List<ServiceRegistrationInfo>? services))
            {
                services = [];
                _registered.Add(registration.InterfaceType, services);
            }

            // If any two services of the same interface tie, throw an error
            if (services.Any(service => service.InterfaceType == registration.InterfaceType && service.Priority == registration.Priority))
            {
                throw new InvalidOperationException($"{registration.ServiceType} ties with another implementation of {registration.InterfaceType} in priority {registration.Priority}.");
            }

            services.Add(registration);
        }

        internal IReadOnlyList<ServiceRegistrationInfo> GetRegisteredServices(Type interfaceType)
        {
            ArgumentNullException.ThrowIfNull(interfaceType);
            return _registered.TryGetValue(interfaceType, out List<ServiceRegistrationInfo>? services) ? services.AsReadOnly() : Array.Empty<ServiceRegistrationInfo>();
        }

        internal IReadOnlyList<ServiceRegistrationInfo> GetRegisteredServices<T>() => GetRegisteredServices(typeof(T));

        private Dictionary<Type, ServiceRegistrationInfo> SelectServices()
        {
            Dictionary<Type, ServiceRegistrationInfo> selected = [];
            foreach (Type interfaceType in _registered.Keys)
            {
                IReadOnlyList<ServiceRegistrationInfo> registrations = GetRegisteredServices(interfaceType);
                selected.Add(interfaceType, SelectService(interfaceType, registrations));
            }

            return selected;
        }

        private ServiceRegistrationInfo SelectService(Type interfaceType, IReadOnlyList<ServiceRegistrationInfo> implementations)
        {
            if (_environment is null)
            {
                throw new NullReferenceException();
            }

            List<ServiceRegistrationInfo> candidates = [.. implementations];
            foreach (ServiceRegistrationInfo registration in implementations)
            {
                if (_environment?.IsServer ?? false && !registration.RequiresServer)
                {
                    candidates.Remove(registration);
                    continue;
                }

                if (_environment?.IsServer ?? false && !registration.RequiresGraphics)
                {
                    candidates.Remove(registration);
                    continue;
                }

                if ((_environment?.RuntimePlatform & registration.RuntimePlatform) == 0)
                {
                    candidates.Remove(registration);
                    continue;
                }

                if ((_environment?.GraphicsAPI & registration.GraphicsAPI) == 0)
                {
                    candidates.Remove(registration);
                    continue;
                }

                if (registration.EngineVersion.Min > _environment?.EngineVersion || _environment?.EngineVersion > registration.EngineVersion.Max)
                {
                    candidates.Remove(registration);
                    continue;
                }
            }

            if (candidates.Count == 0)
            {
                throw new InvalidOperationException($"No valid service candidates for type '{interfaceType.Name}' found after filtering.");
            }

            int highestPriority = candidates.Max(candidate => candidate.Priority);
            List<ServiceRegistrationInfo> highestPriorityCandidates = [.. candidates.Where(candidate => candidate.Priority == highestPriority)];

            if (highestPriorityCandidates.Count > 1)
            {
                string conflicts = string.Join(", ", highestPriorityCandidates.Select(candidate => candidate.ServiceType.FullName));

                throw new InvalidOperationException($"Multiple compatible implementations of '{interfaceType.FullName}' have the same highest priority ({highestPriority}): {conflicts}.");
            }

            return highestPriorityCandidates[0];
        }

        private static DependencyGraph<ServiceRegistrationInfo> BuildDependencyGraph(IReadOnlyDictionary<Type, ServiceRegistrationInfo> selected)
        {
            DependencyGraph<ServiceRegistrationInfo> graph = new();
            foreach (ServiceRegistrationInfo registration in selected.Values)
            {
                graph.Add(registration);
                foreach (Type dependencyType in registration.Dependencies)
                {
                    if (!selected.TryGetValue(dependencyType, out ServiceRegistrationInfo? dependency))
                    {
                        throw new InvalidOperationException($"{registration.ServiceType.Name} requires {dependencyType.Name}, but no compatible service was selected.");
                    }

                    graph.Add(registration, dependency);
                }
            }

            return graph;
        }

        private async Task InitializeTierAsync(ProgressTracker<ServiceRegistrationInfo> tracker, List<ServiceRegistrationInfo> tier, CancellationToken cancellation)
        {
            using CancellationTokenSource tierCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            List<(ServiceRegistrationInfo Registration, IService Service, Task Task)> pending = new(tier.Count);

            foreach (ServiceRegistrationInfo registration in tier)
            {
                IService service = Service.Create(registration.ServiceType);
                TrackedProgress<ServiceRegistrationInfo> progress = new(tracker, registration);
                Task task = Service.HandleInitializeAsync(service, registration, progress, tierCancellation);

                pending.Add((registration, service, task));
            }

            try
            {
                await Task.WhenAll(pending.Select(item => item.Task));
            }
            catch
            {
                throw;
            }
            finally
            {
                foreach ((ServiceRegistrationInfo registration, IService service, Task task) in pending)
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        _services[registration.InterfaceType] = service;
                        _initializationOrder.Add(service);
                    }
                }
            }
        }

        #endregion Registration

        #region Assemblies
        internal void RemoveAssembly(Assembly assembly)
        {
            ArgumentNullException.ThrowIfNull(assembly);
            foreach (List<ServiceRegistrationInfo> services in _registered.Values)
            {
                services.RemoveAll(service => service.SourceAssembly == assembly);
            }

            _scannedAssemblies.Remove(assembly);
        }

        internal void ScanAssemblies(IEnumerable<Assembly> assemblies)
        {
            ArgumentNullException.ThrowIfNull(assemblies);

            foreach (Assembly assembly in assemblies)
            {
                ScanAssembly(assembly);
            }
        }

        internal void ScanAssembly(Assembly assembly)
        {
            ArgumentNullException.ThrowIfNull(assembly);

            if (!_scannedAssemblies.Add(assembly))
            {
                throw new InvalidOperationException($"Cannot register assembly '{assembly.GetName().Name}' twice.");
            }

            try
            {
                foreach (Type serviceType in assembly.GetTypes())
                {
                    if (serviceType.GetCustomAttribute<RegisterServiceAttribute>(false) is RegisterServiceAttribute registration)
                    {
                        RegisterService(serviceType, registration.InterfaceType, registration.Weight, registration.Priority, registration.FailureBehavior);
                    }
                }
            }
            catch
            {
                RemoveAssembly(assembly);
                throw;
            }
        }
        #endregion Assemblies
    }
}
