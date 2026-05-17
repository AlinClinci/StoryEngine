namespace Story.Model
{
    public class StatePropertyDefinition
    {
        public string Key { get; set; } = string.Empty;
        public double Min { get; set; }
        public double Max { get; set; }
        public double Initial { get; set; }
        public string HudLabel { get; set; } = string.Empty;
        public bool VisibleInHud { get; set; }
        public int HudOrder { get; set; }
        public string? OnMinBlock { get; set; }
        public string? OnMaxBlock { get; set; }
    }
}