using System.Text.Json.Serialization;

namespace StoryEngine.Core.Model
{
    public class StatePropertyDefinition
    {
        [JsonPropertyName("key")]
        public string Key { get; set; } = string.Empty;

        [JsonPropertyName("hudLabel")]
        public string HudLabel { get; set; } = string.Empty;

        [JsonPropertyName("min")]
        public int Min { get; set; }

        [JsonPropertyName("max")]
        public int Max { get; set; }

        [JsonPropertyName("initial")]
        public int Initial { get; set; }

        [JsonPropertyName("visibleInHud")]
        public bool VisibleInHud { get; set; }

        [JsonPropertyName("hudOrder")]
        public int HudOrder { get; set; }

        [JsonPropertyName("onMinBlock")]
        public string? OnMinBlock { get; set; }

        [JsonPropertyName("onMaxBlock")]
        public string? OnMaxBlock { get; set; }
    }
}