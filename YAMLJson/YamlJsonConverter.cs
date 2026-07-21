using System.Text.Json;
using YamlDotNet.Serialization;

namespace YAMLJson;

/// <summary>
/// Converts text between YAML and JSON using YamlDotNet for parsing/emitting
/// YAML and System.Text.Json for parsing/emitting JSON.
/// </summary>
internal static class YamlJsonConverter
{
    private static readonly IDeserializer YamlDeserializer = new DeserializerBuilder().Build();
    private static readonly ISerializer YamlSerializer = new SerializerBuilder().Build();
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string YamlToJson(string yaml)
    {
        object? graph = YamlDeserializer.Deserialize<object?>(yaml);
        object? normalized = NormalizeForJson(graph);
        return JsonSerializer.Serialize(normalized, JsonOptions);
    }

    public static string JsonToYaml(string json)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        object? graph = ConvertJsonElement(document.RootElement);
        return YamlSerializer.Serialize(graph);
    }

    // YamlDotNet deserializes mappings as Dictionary<object, object>, whose
    // non-string keys System.Text.Json cannot serialize. Recursively rebuild
    // every mapping as Dictionary<string, object?> so it round-trips to JSON.
    private static object? NormalizeForJson(object? node)
    {
        switch (node)
        {
            case IDictionary<object, object> map:
                var result = new Dictionary<string, object?>();
                foreach (KeyValuePair<object, object> pair in map)
                {
                    result[pair.Key.ToString() ?? string.Empty] = NormalizeForJson(pair.Value);
                }
                return result;

            case List<object> list:
                return list.Select(NormalizeForJson).ToList();

            default:
                return node;
        }
    }

    private static object? ConvertJsonElement(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                var map = new Dictionary<string, object?>();
                foreach (JsonProperty property in element.EnumerateObject())
                {
                    map[property.Name] = ConvertJsonElement(property.Value);
                }
                return map;

            case JsonValueKind.Array:
                return element.EnumerateArray().Select(ConvertJsonElement).ToList();

            case JsonValueKind.String:
                return element.GetString();

            case JsonValueKind.Number:
                return element.TryGetInt64(out long l) ? l : element.GetDouble();

            case JsonValueKind.True:
                return true;

            case JsonValueKind.False:
                return false;

            case JsonValueKind.Null:
            default:
                return null;
        }
    }
}
