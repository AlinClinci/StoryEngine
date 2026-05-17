namespace Story.Model
{
    public enum EffectType
    {
        Add,
        Set
    }

    public class EffectDefinition
    {
        public EffectType Type { get; set; }
        public string Property { get; set; } = string.Empty;
        public double Value { get; set; }
    }
}