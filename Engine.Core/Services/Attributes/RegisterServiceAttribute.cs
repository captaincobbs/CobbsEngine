namespace Engine.Core.Services.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class RegisterServiceAttribute : Attribute
    {
        public Type InterfaceType { get; }
        public int Weight { get; }
        public int Priority { get; }
        public ServiceFailureBehavior FailureBehavior { get; }
        public RegisterServiceAttribute(Type interfaceType, int weight = 1, int priority = 0, ServiceFailureBehavior failureBehavior = ServiceFailureBehavior.StopInitialization)
        {
            InterfaceType = interfaceType;
            Weight = weight;
            Priority = priority;
            FailureBehavior = failureBehavior;
        }
    }
}
