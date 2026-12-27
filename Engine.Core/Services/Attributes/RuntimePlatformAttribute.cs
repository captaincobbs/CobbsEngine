using Engine.Core.Platform;

namespace Engine.Core.Services.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class RuntimePlatformAttribute : Attribute
    {
        public RuntimePlatform RuntimePlatform { get; }

        public RuntimePlatformAttribute(RuntimePlatform runtimePlatform)
        {
            RuntimePlatform = runtimePlatform;
        }
    }
}
