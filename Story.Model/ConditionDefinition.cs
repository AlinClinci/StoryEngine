namespace Story.Model
{
    public enum ConditionType
    {
        Comparison,
        And,
        Or
    }

    public class ConditionDefinition
    {
        public ConditionType Type { get; set; }

        // Pentru COMPARISON
        public string? Property { get; set; }
        public string? Operator { get; set; }
        public double Value { get; set; }

        // Pentru AND / OR
        public List<ConditionDefinition> Conditions { get; set; } = new();
    }
}