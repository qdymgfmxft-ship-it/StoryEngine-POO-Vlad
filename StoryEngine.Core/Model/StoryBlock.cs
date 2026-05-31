using System.Text.Json.Serialization;

namespace StoryEngine.Core.Model
{
    public class StoryBlock
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("isEnding")]
        public bool IsEnding { get; set; }

        [JsonPropertyName("backgroundImagePath")]
        public string? BackgroundImagePath { get; set; }

        [JsonPropertyName("decisions")]
        public List<DecisionDefinition> Decisions { get; set; } = new List<DecisionDefinition>();
    }
}