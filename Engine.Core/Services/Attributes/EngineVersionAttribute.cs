namespace Engine.Core.Services.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class EngineVersionAttribute : Attribute
    {
        public (Version Min, Version? Max) Range { get; }

        public EngineVersionAttribute(Version min)
        {
            Range = (min, null);
        }

        public EngineVersionAttribute(Version min, Version max)
        {
            Range = (min, max);
        }
    }
}
