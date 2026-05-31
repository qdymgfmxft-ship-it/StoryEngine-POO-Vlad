using System.Text.Json.Serialization;

namespace StoryEngine.Core.Model
{
    public class DecisionDefinition
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("targetBlock")]
        public string TargetBlock { get; set; } = string.Empty;

        [JsonPropertyName("iconPath")]
        public string? IconPath { get; set; }

        [JsonPropertyName("condition")]
        public ConditionNode? Condition { get; set; }

        [JsonPropertyName("effects")]
        public List<EffectDefinition> Effects { get; set; } = new List<EffectDefinition>();
    }
}