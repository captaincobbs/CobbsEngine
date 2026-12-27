namespace Engine.Core.Types.Json.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class JsonUnionAttribute : Attribute;

    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class JsonUnionCaseAttribute : Attribute
    {
        public string? Name { get; }

        public JsonUnionCaseAttribute(string name)
        {
            Name = name;
        }

        public JsonUnionCaseAttribute()
        {
        }
    }
}
