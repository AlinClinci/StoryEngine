namespace Story.Engine
{
    public class GameEngine
    {
        private Story.Model.StoryDefinition _story = null!;
        private Dictionary<string, Story.Model.StoryBlock> _blocks = new();
        public GameState State { get; private set; } = new();
        public Story.Model.StoryBlock? CurrentBlock { get; private set; }

        public void LoadStory(Story.Model.StoryDefinition story)
        {
            _story = story;
            _blocks.Clear();
            foreach (var block in story.Blocks)
            {
                _blocks[block.Id] = block;
            }
            State.Initialize(story.Properties);
            CurrentBlock = _blocks.TryGetValue(story.StartBlock, out var startBlock)
                ? startBlock : null;
        }

        public List<Story.Model.DecisionDefinition> GetAvailableDecisions()
        {
            if (CurrentBlock == null) return new();
            return CurrentBlock.Decisions
                .Where(d => d.Condition == null || EvaluateCondition(d.Condition))
                .ToList();
        }

        public string? MakeDecision(Story.Model.DecisionDefinition decision)
        {
            foreach (var effect in decision.Effects)
            {
                ApplyEffect(effect);
            }

            // Verifică redirecționări automate
            foreach (var prop in _story.Properties)
            {
                double val = State.GetValue(prop.Key);
                if (val <= prop.Min && prop.OnMinBlock != null)
                {
                    NavigateTo(prop.OnMinBlock);
                    return prop.OnMinBlock;
                }
                if (val >= prop.Max && prop.OnMaxBlock != null)
                {
                    NavigateTo(prop.OnMaxBlock);
                    return prop.OnMaxBlock;
                }
            }

            NavigateTo(decision.TargetBlock);
            return decision.TargetBlock;
        }

        private void NavigateTo(string blockId)
        {
            if (_blocks.TryGetValue(blockId, out var block))
            {
                CurrentBlock = block;
            }
        }

        private void ApplyEffect(Story.Model.EffectDefinition effect)
        {
            double current = State.GetValue(effect.Property);
            double newValue = effect.Type == Story.Model.EffectType.Add
                ? current + effect.Value
                : effect.Value;
            State.SetValue(effect.Property, newValue);
        }

        public bool EvaluateCondition(Story.Model.ConditionDefinition condition)
        {
            switch (condition.Type)
            {
                case Story.Model.ConditionType.Comparison:
                    double val = State.GetValue(condition.Property!);
                    return condition.Operator switch
                    {
                        "<" => val < condition.Value,
                        "<=" => val <= condition.Value,
                        ">" => val > condition.Value,
                        ">=" => val >= condition.Value,
                        "==" => val == condition.Value,
                        "!=" => val != condition.Value,
                        _ => false
                    };
                case Story.Model.ConditionType.And:
                    return condition.Conditions.All(c => EvaluateCondition(c));
                case Story.Model.ConditionType.Or:
                    return condition.Conditions.Any(c => EvaluateCondition(c));
                default:
                    return false;
            }
        }

        public bool IsGameOver()
        {
            return CurrentBlock == null || CurrentBlock.IsFinal;
        }

        public Story.Model.StoryDefinition GetStory() => _story;
    }
}