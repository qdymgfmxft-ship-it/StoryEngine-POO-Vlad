using System.Text.Json.Serialization;

namespace StoryEngine.Core.Model
{
    public class StoryDefinition
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("startBlock")]
        public string StartBlock { get; set; } = string.Empty;

        [JsonPropertyName("properties")]
        public List<StatePropertyDefinition> Properties { get; set; } = new List<StatePropertyDefinition>();

        [JsonPropertyName("blocks")]
        public List<StoryBlock> Blocks { get; set; } = new List<StoryBlock>();
    }
}