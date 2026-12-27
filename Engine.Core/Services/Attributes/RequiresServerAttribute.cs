namespace Engine.Core.Services.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class RequiresServerAttribute : Attribute
    {
        public RequiresServerAttribute() { }
    }
}
