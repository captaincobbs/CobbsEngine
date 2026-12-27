namespace Engine.Core.Services
{
    /// <summary>Implements shared service functionality and lifecycle defaults</summary>
    public abstract class Service : IService
    {
        public bool Initialized { get; protected set; } = false;

        Type IService.Implementation => Implementation;
        /// <summary>The service interface that this <see cref="Service"/> implements.</summary>
        internal abstract Type Implementation { get; }

        Task IService.InitializeAsync(IProgress<float> progress, CancellationToken cancellation) => InitializeAsync(progress, cancellation);
        /// <summary>Initializes the <see cref="Service"/> and reports its progress through the specified <see cref="IProgress{T}"/>.</summary>
        /// <param name="progress">The <see cref="IProgress{float}"/> reports progress through</param>
        /// <param name="cancellation">Token used to cancel Initialization</param>
        internal virtual Task InitializeAsync(IProgress<float> progress, CancellationToken cancellation)
        {
            progress?.Report(1f);
            return Task.CompletedTask;
        }

        Task IService.ShutdownAsync() => ShutdownAsync();
        /// <summary>Shuts down the <see cref="Service"/>, allowing the program to gracefully shut down.</summary>
        internal virtual Task ShutdownAsync() => Task.CompletedTask;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>Releases resources used by this <see cref="Service"/>.</summary>
        /// <param name="disposing">Whether managed resources should also be disposed.</param>
        protected virtual void Dispose(bool disposing) { }

        #region Static
        protected static ServiceManager? Services { get; private set; }

        internal static void RegisterManager(ServiceManager services)
        {
            Services = services;
        }

        public static T? Get<T>() where T : class, IService => Services?.Get<T>() ?? null;
        public static bool TryGet<T>(out T? service) where T : class, IService
        {
            service = default;
            return Services?.TryGet<T>(out service) ?? false;
        }
        public static bool Contains<T>() where T : class, IService => Services?.Contains<T>() ?? false;

        internal static IService Create(Type serviceType)
        {
            object? instance = Activator.CreateInstance(serviceType);
            return instance as IService ?? throw new InvalidOperationException($"Could not create {serviceType.FullName}");
        }

        internal static async Task HandleInitializeAsync(IService service, ServiceRegistrationInfo registration, IProgress<float> progress, CancellationTokenSource tokenSource)
        {
            try
            {
                await service.InitializeAsync(progress, tokenSource.Token);
            }
            catch (Exception ex)
            {
                if (registration.FailureBehavior == ServiceFailureBehavior.Ignore)
                {
                    Diagnostics.Exception(ex, $"Exception during {registration.ServiceType.Name}.{nameof(service.InitializeAsync)}");
                    return;
                }

                await tokenSource.CancelAsync();
                throw;
            }
        }

        internal static async Task HandleShutdownAsync(List<IService> services, List<Exception> exceptions)
        {
            for (int i = services.Count - 1; i >= 0; i--)
            {
                try
                {
                    await services[i].ShutdownAsync();
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                }
            }
        }
        #endregion
    }

    /// <summary>Associates a concrete service with its service interface</summary>
    /// <typeparam name="TInterface">An interface which extends <see cref="IService"/> that the service is an implementation of</typeparam>
    public abstract class Service<TInterface> : Service where TInterface : IService
    {
        internal override Type Implementation => typeof(TInterface);
    }
}
