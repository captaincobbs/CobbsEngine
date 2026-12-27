namespace Engine.Core.Settings
{
    public sealed class DynamicSettings : Settings
    {
        public void Define(string name, Type type, object? defaultValue, bool serializeDefault = true, SettingNullBehavior nullBehavior = SettingNullBehavior.Reject, string? serializationName = null)
        {
            Register(name, type, serializeDefault, nullBehavior, serializationName);
            this[name] = defaultValue;
        }

        public void Define<T>(string name, T defaultValue, bool serializeDefault = true, SettingNullBehavior nullBehavior = SettingNullBehavior.Reject, string? serializationName = null)
        {
            Define(name, typeof(T), defaultValue, serializeDefault, nullBehavior, serializationName);
        }

        public TSettings CreateFrom<TSettings>() where TSettings : Settings, new()
        {
            if (typeof(TSettings) == typeof(DynamicSettings))
            {
                throw new InvalidOperationException($"{nameof(CreateFrom)} cannot be used to create another {nameof(DynamicSettings)}.");
            }

            TSettings settings = new();
            settings.ApplyOverrides(this);
            return settings;
        }
    }
}
