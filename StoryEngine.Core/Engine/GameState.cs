using System;
using System.Collections.Generic;
using StoryEngine.Core.Model;

namespace StoryEngine.Core.Engine
{
    public class GameState
    {
        public string CurrentBlockId { get; set; } = string.Empty;
        public Dictionary<string, int> Properties { get; set; } = new Dictionary<string, int>();

        
        public void Initialize(StoryDefinition story)
        {
            CurrentBlockId = story.StartBlock;
            Properties.Clear();
            foreach (var prop in story.Properties)
            {
                Properties[prop.Key] = Clamp(prop.Initial, prop.Min, prop.Max);
            }
        }

        
        public void ApplyDelta(string key, int delta, int min, int max)
        {
            int current = Properties.ContainsKey(key) ? Properties[key] : 0;
            Properties[key] = Clamp(current + delta, min, max);
        }

        
        public void SetValue(string key, int value, int min, int max)
        {
            Properties[key] = Clamp(value, min, max);
        }

        private int Clamp(int value, int min, int max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
    }
}