using System.Text.Json;
using System.Text.Json.Serialization;

using Engine.Core.Types.Json.Attributes;

namespace Engine.Core.Types.Json
{
    public sealed class JsonUnionConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsDefined(
                typeof(JsonUnionAttribute), false);
        }

        public override JsonConverter CreateConverter(
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            Type converterType = typeof(JsonUnionConverter<>)
                .MakeGenericType(typeToConvert);

            return (JsonConverter)Activator.CreateInstance(
                converterType,
                typeToConvert)!;
        }
    }
}
