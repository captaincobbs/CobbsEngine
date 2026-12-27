using System.Text.Json;
using System.Text.Json.Serialization;

namespace Engine.Core.Settings
{
    public sealed class SettingsSerializerOptions
    {
        private readonly List<JsonConverter> _converters = [];

        private JsonSerializerOptions? _cachedOptions;

        public void RegisterConverter<T>(JsonConverter<T> converter)
        {
            RegisterConverter((JsonConverter)converter);
        }

        public void RegisterConverter(JsonConverter converter)
        {
            ArgumentNullException.ThrowIfNull(converter);

            _converters.Add(converter);
            _cachedOptions = null;
        }

        internal JsonSerializerOptions Get()
        {
            if (_cachedOptions is not null)
            {
                return _cachedOptions;
            }

            JsonSerializerOptions options = new()
            {
                WriteIndented = true
            };

            options.Converters.Add(new JsonStringEnumConverter());
            foreach (JsonConverter converter in _converters)
            {
                options.Converters.Add(converter);
            }

            _cachedOptions = options;
            return options;
        }
    }
}
