using System.Collections;
using System.Reflection;
using System.Text.Json;

using Engine.Core.Settings.Attributes;

namespace Engine.Core.Settings
{
    public abstract class Settings : IEnumerable<KeyValuePair<string, object?>>, ICloneable, IEquatable<Settings>
    {
        protected readonly Dictionary<string, SettingDefinition> Definitions = [];
        internal IReadOnlyDictionary<string, SettingDefinition> SettingDefinitions => Definitions;
        protected readonly Dictionary<string, object?> Properties = [];

        private readonly Dictionary<string, JsonElement> _unknownProperties = [];
        internal IReadOnlyDictionary<string, JsonElement> UnknownProperties => _unknownProperties;

        private readonly Dictionary<string, PropertyInfo> _registeredProperties = [];

        protected Settings()
        {
            RegisterProperties();
        }

        private void RegisterProperties()
        {
            PropertyInfo[] properties = GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            foreach (PropertyInfo property in properties)
            {
                RegisterSettingAttribute? attribute = property.GetCustomAttribute<RegisterSettingAttribute>();

                if (attribute is null)
                {
                    continue;
                }

                if (property.GetMethod is null || property.SetMethod is null)
                {
                    throw new InvalidOperationException($"Setting property '{property.Name}' must be readable and writable");
                }

                if (Definitions.ContainsKey(attribute.Name))
                {
                    throw new InvalidOperationException($"Setting '{attribute.Name}' is already registered.");
                }

                _registeredProperties.Add(attribute.Name, property);
                Register(attribute.Name, property.PropertyType, attribute.SerializeDefault, attribute.NullBehavior, attribute.SerializationName);
            }
        }

        protected void Register(string name, Type type, bool serializeDefault = true, SettingNullBehavior nullBehavior = SettingNullBehavior.Reject, string? serializationName = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
            ArgumentNullException.ThrowIfNull(type, nameof(type));

            serializationName ??= name;
            ArgumentException.ThrowIfNullOrWhiteSpace(serializationName, nameof(serializationName));

            if (!Enum.IsDefined(nullBehavior))
            {
                throw new ArgumentOutOfRangeException(nameof(nullBehavior));
            }

            if (Definitions.ContainsKey(name))
            {
                throw new InvalidOperationException($"Setting '{name}' is already registered.");
            }

            if (Definitions.Values.Any(x => x.SerializationName == serializationName))
            {
                throw new InvalidOperationException($"Serialization name '{serializationName}' is already registered.");
            }

            SettingDefinition definition = new SettingDefinition(name, type, serializeDefault, nullBehavior, serializationName);
            Definitions.Add(name, definition);
            Properties.Add(name, type.IsValueType ? Activator.CreateInstance(type) : null);
        }

        public object? this[string key]
        {
            get
            {
                if (_registeredProperties.TryGetValue(key, out PropertyInfo? property))
                {
                    return property.GetValue(this);
                }

                return Properties.TryGetValue(key, out object? value) ? value : throw new KeyNotFoundException(key);
            }
            set
            {
                if (!Definitions.TryGetValue(key, out SettingDefinition? definition))
                {
                    throw new KeyNotFoundException(key);
                }

                ValidateValue(definition, value);
                if (_registeredProperties.TryGetValue(key, out PropertyInfo? property))
                {
                    property.SetValue(this, value);
                }
                else
                {
                    Properties[key] = value;
                }
            }
        }

        public bool Contains(string key) => Properties.ContainsKey(key);

        public T? Get<T>(string key) => TryGet<T>(key, out T? value) ? value : default;

        public bool TryGet<T>(string key, out T? value)
        {
            value = default;
            if (!Properties.TryGetValue(key, out object? raw))
            {
                return false;
            }

            if (raw is null)
            {
                return true;
            }

            if (raw is not T typed)
            {
                return false;
            }

            value = typed;
            return true;
        }

        public IEnumerable<string> GetKeys() => Properties.Keys;

        /// <summary>Merge a settings object into this one, overriding the values of any Definitions for each key</summary>
        /// <param name="settings"></param>
        public void ApplyOverrides(Settings settings)
        {
            foreach ((string key, object? value) in settings)
            {
                if (Definitions.ContainsKey(key))
                {
                    this[key] = value;
                }
            }
        }

        public void CopyFrom(Settings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            ApplyOverrides(settings);
        }

        public void Load(IEnumerable<KeyValuePair<string, object?>> settings)
        {
            foreach ((string? key, object? value) in settings)
            {
                if (Definitions.ContainsKey(key))
                {
                    this[key] = value;
                }
            }
        }

        object ICloneable.Clone() => Clone();
        public Settings Clone()
        {
            Settings clone = (Settings)Activator.CreateInstance(GetType())!;
            foreach ((string key, object? value) in Properties)
            {
                clone[key] = value;
            }

            foreach ((string name, JsonElement value) in _unknownProperties)
            {
                clone.SetUnknownProperty(name, value);
            }

            return clone;
        }

        protected virtual void ValidateValue(SettingDefinition definition, object? value)
        {
            if (value is null)
            {
                if (definition.NullBehavior == SettingNullBehavior.Reject
                    || (definition.Type.IsValueType && Nullable.GetUnderlyingType(definition.Type) is null))
                {
                    throw new ArgumentNullException(definition.Name);
                }

                return;
            }

            Type expected = Nullable.GetUnderlyingType(definition.Type) ?? definition.Type;
            if (!expected.IsInstanceOfType(value))
            {
                throw new ArgumentException($"Setting '{definition.Name}. expects '{expected.Name}', but received '{value.GetType().Name}'.");
            }
        }

        internal void SetUnknownProperty(string name, JsonElement value)
        {
            _unknownProperties[name] = value.Clone();
        }

        internal void RemoveUnknownProperty(string name)
        {
            _unknownProperties.Remove(name);
        }

        internal void ClearUnknownProperties()
        {
            _unknownProperties.Clear();
        }

        internal SettingDefinition? FindBySerializationName(string name)
        {
            return Definitions.Values.FirstOrDefault(x => x.SerializationName == name);
        }

        public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
        {
            foreach (string key in Definitions.Keys)
            {
                yield return new KeyValuePair<string, object?>(key, this[key]);
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public bool Equals(Settings? other)
        {
            if (other is null)
            {
                return false;
            }

            return other.Count() == this.Count() && !this.Except(other).Any();
        }
    }
}
