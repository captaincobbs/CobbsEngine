using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Engine.Core.Types.Json.Attributes
{
    public sealed class JsonUnionConverter<TUnion> : JsonConverter<TUnion>
    where TUnion : class
    {
        private readonly Dictionary<string, Type> _namedVariants = [];
        private readonly Type[] _valueVariants;

        public JsonUnionConverter(Type unionType)
        {
            Type[] variants = unionType.GetNestedTypes(
                BindingFlags.Public | BindingFlags.NonPublic);

            foreach (Type variant in variants)
            {
                if (!typeof(TUnion).IsAssignableFrom(variant))
                    continue;

                JsonUnionCaseAttribute? attribute = variant.GetCustomAttribute<JsonUnionCaseAttribute>();

                if (attribute is null)
                    continue;

                if (attribute.Name is not null)
                {
                    _namedVariants.Add(attribute.Name, variant);
                }
            }

            _valueVariants = [.. variants
                .Where(t =>
                    typeof(TUnion).IsAssignableFrom(t) &&
                    t.GetCustomAttribute<JsonUnionCaseAttribute>() is { Name: null } &&
                    t.GetConstructors().Any(c => c.GetParameters().Length == 1))];
        }

        public override TUnion? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            object? result;

            if (reader.TokenType == JsonTokenType.String)
            {
                string? name = reader.GetString();

                if (name is null ||
                    !_namedVariants.TryGetValue(name, out Type? variant))
                {
                    throw new JsonException(
                        $"Unknown {typeof(TUnion).Name} variant: '{name}'.");
                }

                result = Activator.CreateInstance(variant);
            }
            else if (reader.TokenType == JsonTokenType.Number)
            {
                if (_valueVariants.Length != 1)
                {
                    throw new JsonException(
                        $"Expected exactly one value variant for {typeof(TUnion).Name}.");
                }

                Type variant = _valueVariants[0];

                ConstructorInfo constructor = variant
                    .GetConstructors()
                    .Single(c => c.GetParameters().Length == 1);

                Type parameterType = constructor.GetParameters()[0].ParameterType;

                object? value = JsonSerializer.Deserialize(
                    ref reader,
                    parameterType,
                    options);

                result = constructor.Invoke([value]);
            }
            else
            {
                throw new JsonException(
                    $"Unexpected JSON token for {typeof(TUnion).Name}.");
            }

            return Normalize((TUnion)result!);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TUnion value,
            JsonSerializerOptions options)
        {
            value = Normalize(value)!;
            Type variant = value.GetType();

            JsonUnionCaseAttribute attribute = variant.GetCustomAttribute<JsonUnionCaseAttribute>() ?? throw new JsonException($"Unknown union variant: {variant.Name}.");
            if (attribute.Name is not null)
            {
                writer.WriteStringValue(attribute.Name);
                return;
            }

            ConstructorInfo constructor = variant.GetConstructors().Single(c => c.GetParameters().Length == 1);
            ParameterInfo parameter = constructor.GetParameters()[0];
            PropertyInfo property = variant.GetProperty(
                parameter.Name!,
                BindingFlags.Public | BindingFlags.Instance |
                BindingFlags.IgnoreCase)
                ?? throw new JsonException(
                    $"Could not find value property for {variant.Name}.");

            JsonSerializer.Serialize(writer, property.GetValue(value), property.PropertyType, options);
        }

        private static TUnion Normalize(TUnion value)
        {
            if (value is IJsonUnionValue normalizable)
                return (TUnion)normalizable.Normalize();

            return value;
        }
    }
}
