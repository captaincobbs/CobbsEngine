namespace Engine.Core.Types
{
    public enum LifecycleState
    {
        NotStarted,
        Initializing,
        Ready,
        Cancelled,
        Failed,
        ShuttingDown,
        ShutDown,
    }
}
