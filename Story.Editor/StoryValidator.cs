using Story.Model;

namespace Story.Editor
{
    public static class StoryValidator
    {
        public static List<string> Validate(StoryDefinition story)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(story.Title))
                errors.Add("Titlul poveștii lipsește.");

            if (string.IsNullOrWhiteSpace(story.StartBlock))
                errors.Add("Blocul de start lipsește.");

            var blockIds = story.Blocks.Select(b => b.Id).ToList();

            if (!string.IsNullOrWhiteSpace(story.StartBlock) && !blockIds.Contains(story.StartBlock))
                errors.Add($"Blocul de start '{story.StartBlock}' nu există.");

            // Unicitate blocuri
            var dupBlocks = blockIds.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key);
            foreach (var dup in dupBlocks)
                errors.Add($"ID bloc duplicat: '{dup}'");

            // Unicitate proprietăți
            var propKeys = story.Properties.Select(p => p.Key).ToList();
            var dupProps = propKeys.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key);
            foreach (var dup in dupProps)
                errors.Add($"Proprietate duplicată: '{dup}'");

            // Validare proprietăți
            foreach (var prop in story.Properties)
            {
                if (prop.Min > prop.Max)
                    errors.Add($"Proprietatea '{prop.Key}': min > max");
                if (prop.Initial < prop.Min || prop.Initial > prop.Max)
                    errors.Add($"Proprietatea '{prop.Key}': valoarea inițială nu e între min și max");
                if (prop.OnMinBlock != null && !blockIds.Contains(prop.OnMinBlock))
                    errors.Add($"Proprietatea '{prop.Key}': onMinBlock '{prop.OnMinBlock}' nu există");
                if (prop.OnMaxBlock != null && !blockIds.Contains(prop.OnMaxBlock))
                    errors.Add($"Proprietatea '{prop.Key}': onMaxBlock '{prop.OnMaxBlock}' nu există");
            }

            // Validare blocuri și decizii
            foreach (var block in story.Blocks)
            {
                if (string.IsNullOrWhiteSpace(block.Id))
                    errors.Add("Un bloc are ID-ul gol.");

                foreach (var decision in block.Decisions)
                {
                    if (string.IsNullOrWhiteSpace(decision.TargetBlock))
                        errors.Add($"Blocul '{block.Id}': o decizie nu are bloc țintă.");
                    else if (!blockIds.Contains(decision.TargetBlock))
                        errors.Add($"Blocul '{block.Id}': blocul țintă '{decision.TargetBlock}' nu există.");

                    foreach (var effect in decision.Effects)
                    {
                        if (!propKeys.Contains(effect.Property))
                            errors.Add($"Blocul '{block.Id}': efectul referă proprietatea necunoscută '{effect.Property}'");
                    }

                    if (decision.Condition != null)
                        ValidateCondition(decision.Condition, propKeys, block.Id, errors);
                }
            }

            return errors;
        }

        private static void ValidateCondition(ConditionDefinition cond, List<string> propKeys, string blockId, List<string> errors)
        {
            if (cond.Type == ConditionType.Comparison)
            {
                if (cond.Property != null && !propKeys.Contains(cond.Property))
                    errors.Add($"Blocul '{blockId}': condiția referă proprietatea necunoscută '{cond.Property}'");
            }
            else
            {
                foreach (var child in cond.Conditions)
                    ValidateCondition(child, propKeys, blockId, errors);
            }
        }
    }
}