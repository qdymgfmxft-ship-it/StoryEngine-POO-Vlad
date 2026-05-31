using System;
using System.Collections.Generic;
using System.Linq;
using StoryEngine.Core.Model;

namespace StoryEngine.Core.Engine
{
    public class GameEngine
    {
        public StoryDefinition Story { get; private set; }
        public GameState State { get; private set; }
        private Dictionary<string, StoryBlock> _blocksMap;
        private Dictionary<string, StatePropertyDefinition> _propertiesMap;

        public GameEngine(StoryDefinition story)
        {
            Story = story ?? throw new ArgumentNullException(nameof(story));
            State = new GameState();
            State.Initialize(story);

            
            _blocksMap = story.Blocks.ToDictionary(b => b.Id);
            _propertiesMap = story.Properties.ToDictionary(p => p.Key);
        }

        public StoryBlock GetCurrentBlock()
        {
            if (_blocksMap.TryGetValue(State.CurrentBlockId, out var block))
            {
                return block;
            }
            throw new InvalidOperationException($"Blocul cu ID-ul '{State.CurrentBlockId}' nu există în poveste.");
        }

        
        public List<DecisionDefinition> GetAvailableDecisions(StoryBlock block)
        {
            return block.Decisions.Where(d => EvaluateCondition(d.Condition)).ToList();
        }

        
        public void ExecuteDecision(DecisionDefinition decision)
        {
            
            foreach (var effect in decision.Effects)
            {
                if (_propertiesMap.TryGetValue(effect.Property, out var propDef))
                {
                    if (effect.Type.Equals("SET", StringComparison.OrdinalIgnoreCase))
                    {
                        State.SetValue(effect.Property, effect.Value, propDef.Min, propDef.Max);
                    }
                    else 
                    {
                        State.ApplyDelta(effect.Property, effect.Value, propDef.Min, propDef.Max);
                    }
                }
            }

            
            foreach (var propDef in Story.Properties)
            {
                int currentVal = State.Properties[propDef.Key];
                if (currentVal == propDef.Min && !string.IsNullOrEmpty(propDef.OnMinBlock))
                {
                    State.CurrentBlockId = propDef.OnMinBlock;
                    return;
                }
                if (currentVal == propDef.Max && !string.IsNullOrEmpty(propDef.OnMaxBlock))
                {
                    State.CurrentBlockId = propDef.OnMaxBlock;
                    return;
                }
            }

            
            State.CurrentBlockId = decision.TargetBlock;
        }

        
        public bool EvaluateCondition(ConditionNode? node)
        {
            if (node == null) return true; 

            if (node.Type.Equals("AND", StringComparison.OrdinalIgnoreCase))
            {
                if (node.Conditions == null || node.Conditions.Count == 0) return true;
                return node.Conditions.All(c => EvaluateCondition(c));
            }

            if (node.Type.Equals("OR", StringComparison.OrdinalIgnoreCase))
            {
                if (node.Conditions == null || node.Conditions.Count == 0) return true;
                return node.Conditions.Any(c => EvaluateCondition(c));
            }

            if (node.Type.Equals("COMPARISON", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrEmpty(node.Property) || !State.Properties.ContainsKey(node.Property))
                    return false;

                int currentVal = State.Properties[node.Property];
                int targetVal = node.Value ?? 0;

                return node.Operator switch
                {
                    "<" => currentVal < targetVal,
                    "<=" => currentVal <= targetVal,
                    ">" => currentVal > targetVal,
                    ">=" => currentVal >= targetVal,
                    "==" => currentVal == targetVal,
                    "!=" => currentVal != targetVal,
                    _ => false
                };
            }

            return false;
        }
    }
}