using System.Text.Json.Serialization;

namespace StoryEngine.Core.Model
{
    public class ConditionNode
    {
       
        [JsonPropertyName("type")]
        public string Type { get; set; } = "COMPARISON";

        
        [JsonPropertyName("property")]
        public string? Property { get; set; }

        
        [JsonPropertyName("operator")]
        public string? Operator { get; set; }

        
        [JsonPropertyName("value")]
        public int? Value { get; set; }

        
        [JsonPropertyName("conditions")]
        public List<ConditionNode>? Conditions { get; set; }
    }
}