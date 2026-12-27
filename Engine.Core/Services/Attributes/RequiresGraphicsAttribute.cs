namespace Engine.Core.Services.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class RequiresGraphicsAttribute : Attribute
    {
        public RequiresGraphicsAttribute() { }
    }
}
