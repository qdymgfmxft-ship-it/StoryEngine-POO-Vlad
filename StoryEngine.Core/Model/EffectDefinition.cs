using System.Text.Json.Serialization;

namespace StoryEngine.Core.Model
{
    public class EffectDefinition
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "ADD";

        [JsonPropertyName("property")]
        public string Property { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public int Value { get; set; }
    }
}