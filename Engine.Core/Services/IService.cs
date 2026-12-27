namespace Engine.Core.Services
{
    /// <summary>Defines the common service contract and lifecycle</summary>
    public interface IService: IDisposable
    {
        /// <summary>Returns <see langword="true"/> if the <see cref="Service"/> has finished initializing, otherwise <see langword="false"/>.</summary>
        bool Initialized { get; }

        /// <summary>The service interface that this <see cref="Service"/> implements.</summary>
        internal Type Implementation { get; }

        /// <summary>Initializes the <see cref="Service"/> and reports its progress through the specified <see cref="IProgress{T}"/>.</summary>
        /// <param name="progress">The <see cref="IProgress{float}"/> reports progress through</param>
        /// <param name="cancellation">Token used to cancel Initialization</param>
        internal Task InitializeAsync(IProgress<float> progress, CancellationToken cancellation);

        /// <summary>Shuts down the <see cref="Service"/>, allowing the program to gracefully shut down.</summary>
        internal Task ShutdownAsync();
    }
}
