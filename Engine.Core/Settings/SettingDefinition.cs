namespace Engine.Core.Settings
{
    public sealed class SettingDefinition
    {
        public string Name { get; }
        public string SerializationName { get; }
        public Type Type { get; }

        public bool SerializeDefault { get; }
        public SettingNullBehavior NullBehavior { get; }

        public SettingDefinition(string name, Type type, bool serializeDefault = true, SettingNullBehavior nullBehavior = SettingNullBehavior.Reject, string? serializationName = null)
        {
            Name = name;
            Type = type;
            SerializeDefault = serializeDefault;
            NullBehavior = nullBehavior;
            SerializationName = serializationName ?? name;
        }
    }

    public enum SettingNullBehavior
    {
        Reject,
        Include,
        Omit,
    }
}
