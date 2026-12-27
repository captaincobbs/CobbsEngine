using System.Text.Json;

namespace Engine.Core.Settings
{
    public class SettingsManager : ISettingsManager
    {
        internal const string FileName = "settings.json";

        private readonly Dictionary<Type, ISettingsSection> Sections = [];
        private readonly Dictionary<Type, Settings> SettingsLookup = [];

        private readonly Dictionary<string, JsonElement> RawSettings = [];
        private readonly Dictionary<string, Settings> Overrides = [];

        private readonly List<SettingsValidationResult> _validationResults = [];
        public IReadOnlyList<SettingsValidationResult> ValidationResults => _validationResults;

        public SettingsSerializerOptions SerializerOptions { get; } = new();

        private bool _initialized = false;
        private string? _settingsPath;

        internal SettingsManager()
        {

        }

        void ISettingsManager.Initialize(string settingsPath)
        {
            if (_initialized)
            {
                throw new InvalidOperationException($"Cannot initialize an already initialized {nameof(SettingsManager)}");
            }

            _settingsPath = settingsPath;
            _initialized = true;
        }

        void ISettingsManager.Shutdown()
        {
            Serialize().GetAwaiter().GetResult();
        }

        public void RegisterSection<TSection>() where TSection : ISettingsSection, new()
        {
            if (Sections.ContainsKey(typeof(TSection)))
            {
                throw new InvalidOperationException("Section already registered.");
            }

            TSection section = new();

            if (string.IsNullOrWhiteSpace(section.Key))
            {
                throw new InvalidOperationException("Settings section key cannot be empty");
            }

            if (Sections.Values.Any(x => x.Key == section.Key))
            {
                throw new InvalidOperationException($"Settings key '{section.Key}' is already registered.");
            }

            section.Initialize();
            if (SettingsLookup.ContainsKey(section.Settings.GetType()))
            {
                throw new InvalidOperationException($"Settings type '{section.Settings.GetType().Name}' is already registered.");
            }

            PopulationSection(section);

            Sections.Add(typeof(TSection), section);
            SettingsLookup.Add(section.Settings.GetType(), section.Settings);
        }

        public bool Contains<TSettings>() where TSettings : Settings => SettingsLookup.ContainsKey(typeof(TSettings));
        public TSettings Get<TSettings>() where TSettings : Settings
        {
            if (SettingsLookup.TryGetValue(typeof(TSettings), out Settings? settings))
            {
                return (TSettings)settings;
            }

            throw new InvalidOperationException($"No settings section registered for {typeof(TSettings).Name}.");
        }

        public bool TryGet<TSettings>(out TSettings? settings) where TSettings : Settings
        {
            if (SettingsLookup.TryGetValue(typeof(TSettings), out Settings? raw))
            {
                settings = (TSettings)raw;
                return true;
            }

            settings = null;
            return false;
        }

        public TSection GetSection<TSection>() where TSection : ISettingsSection
        {
            if (Sections.TryGetValue(typeof(TSection), out ISettingsSection? raw))
            {
                return (TSection)raw;
            }

            throw new InvalidOperationException($"No registered settings section of {typeof(TSection).Name}.");
        }

        public bool TryGetSection<TSection>(out TSection? section) where TSection : ISettingsSection
        {
            if (Sections.TryGetValue(typeof(TSection), out ISettingsSection? raw))
            {
                section = (TSection)raw;
                return true;
            }

            section = default;
            return false;
        }

        // Serializes to file
        public async Task Serialize()
        {
            await using (MemoryStream stream = new())
            {
                using (Utf8JsonWriter writer = new(stream, new JsonWriterOptions() { Indented = true }))
                {
                    writer.WriteStartObject();

                    foreach ((string? key, JsonElement raw) in RawSettings)
                    {
                        if (Sections.Values.Any(x => x.Key == key))
                        {
                            continue;
                        }

                        writer.WritePropertyName(key);
                        raw.WriteTo(writer);
                    }

                    foreach (ISettingsSection section in Sections.Values)
                    {
                        if (!section.ShouldSerialize)
                        {
                            continue;
                        }

                        writer.WritePropertyName(section.Key);
                        SerializeSettings(writer, section);
                    }

                    writer.WriteEndObject();
                }

                await File.WriteAllBytesAsync(_settingsPath!, stream.ToArray());
            }
        }

        private void SerializeSettings(Utf8JsonWriter writer, ISettingsSection section)
        {
            writer.WriteStartObject();
            Settings settings = section.Settings;
            foreach ((string? key, object? value) in settings)
            {
                SettingDefinition definition = settings.SettingDefinitions[key];

                // Omit values equal to their defaults when requested
                if (!definition.SerializeDefault && Equals(value, section.Default[key]))
                {
                    continue;
                }

                // Omit null values when requested
                if (value is null)
                {
                    if (definition.NullBehavior != SettingNullBehavior.Include)
                    {
                        continue;
                    }

                    writer.WriteNull(definition.SerializationName);
                    continue;
                }

                writer.WritePropertyName(definition.SerializationName);
                JsonSerializer.Serialize(writer, value, definition.Type, SerializerOptions.Get());
            }

            foreach ((string name, JsonElement value) in settings.UnknownProperties)
            {
                if (settings.SettingDefinitions.Values.Any(x => x.SerializationName == name))
                {
                    continue;
                }

                writer.WritePropertyName(name);
                value.WriteTo(writer);
            }

            writer.WriteEndObject();
        }

        // Deserializes from file
        public async Task Deserialize()
        {
            if (!File.Exists(_settingsPath!))
            {
                // File doesn't save anymore, save what we have then return, there is nothing to deserialize
                await Serialize();
                return;
            }

            await using (FileStream stream = File.OpenRead(_settingsPath!))
            {
                using (JsonDocument document = await JsonDocument.ParseAsync(stream))
                {
                    if (document.RootElement.ValueKind != JsonValueKind.Object)
                    {
                        throw new JsonException("Settings root must be a JSON object.");
                    }

                    RawSettings.Clear();
                    foreach (JsonProperty property in document.RootElement.EnumerateObject())
                    {
                        RawSettings[property.Name] = property.Value.Clone();
                    }
                }
            }

            foreach (ISettingsSection section in Sections.Values)
            {
                PopulationSection(section);
            }
        }

        private void DeserializeInto(Settings settings, JsonElement raw)
        {
            settings.ClearUnknownProperties();
            if (raw.ValueKind != JsonValueKind.Object)
            {
                throw new JsonException("Settings section must be a JSON object.");
            }

            foreach (JsonProperty property in raw.EnumerateObject())
            {
                SettingDefinition? definition = settings.FindBySerializationName(property.Name);

                if (definition is null)
                {
                    settings.SetUnknownProperty(property.Name, property.Value);
                    continue;
                }

                object? value = property.Value.ValueKind == JsonValueKind.Null
                    ? null
                    : JsonSerializer.Deserialize(property.Value.GetRawText(), definition.Type, SerializerOptions.Get());
                settings[definition.Name] = value;
            }
        }

        private void ValidateSection(ISettingsSection section)
        {
            List<SettingsValidationResult> results = [.. section.Validate()];
            _validationResults.AddRange(results);

            List<SettingsValidationResult> errors = [.. results.Where(x => x.IsError)];
            if (errors.Count > 0)
            {
                throw new InvalidOperationException($"Settings validation failed for '{section.Key}':\n {string.Join("\n", errors.Select(x => $"{x.Key}: {x.Message}"))}");
            }
        }

        // Ex: SettingsManager.SetOverrides("engine", launchSettings);
        public void SetOverrides(string key, Settings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            Overrides[key] = settings;
            ISettingsSection? section = Sections.Values.FirstOrDefault(x => x.Key == key);

            if (section is null)
            {
                return;
            }

            ApplyOverridesTransactional(section, settings);
            ValidateSection(section!);
        }

        private void ApplyOverridesTransactional(ISettingsSection section, Settings overrides)
        {
            Settings candidate = section.Settings.Clone();
            candidate.ApplyOverrides(overrides);
            List<SettingsValidationResult> results = [.. section.ValidateSettings(candidate)];
            List<SettingsValidationResult> errors = [.. results.Where(x => x.IsError)];

            if (errors.Count > 0)
            {
                throw new InvalidOperationException($"Settings validation failed for '{section.Key}':\n{string.Join("\n", errors.Select(x => $"{x.Key}: {x.Message}"))}");
            }
            section.Settings.CopyFrom(candidate);
            _validationResults.AddRange(results);
        }

        private void PopulationSection(ISettingsSection section)
        {
            section.Settings.CopyFrom(section.Default);
            if (RawSettings.TryGetValue(section.Key, out JsonElement raw))
            {
                DeserializeInto(section.Settings, raw);
            }

            if (Overrides.TryGetValue(section.Key, out Settings? overrides))
            {
                section.Settings.ApplyOverrides(overrides);
            }

            ValidateSection(section);
        }
    }
}
