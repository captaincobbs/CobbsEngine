namespace Engine.Core.Settings.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class RegisterSettingAttribute: Attribute
    {
        public string Name { get; }
        public string? SerializationName { get; }
        public bool SerializeDefault { get; }
        public SettingNullBehavior NullBehavior { get; }

        public RegisterSettingAttribute(string name, string? serializationName = null, bool serializeDefault = true, SettingNullBehavior nullBehavior = SettingNullBehavior.Reject)
        {
            Name = name;
            SerializeDefault = serializeDefault;
            NullBehavior = nullBehavior;
        }
    }
}
