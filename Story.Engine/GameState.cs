namespace Story.Engine
{
    public class GameState
    {
        private Dictionary<string, double> _properties = new();
        private List<Story.Model.StatePropertyDefinition> _definitions = new();

        public void Initialize(List<Story.Model.StatePropertyDefinition> definitions)
        {
            _definitions = definitions;
            _properties.Clear();
            foreach (var def in definitions)
            {
                _properties[def.Key] = def.Initial;
            }
        }

        public double GetValue(string key)
        {
            return _properties.TryGetValue(key, out var val) ? val : 0;
        }

        public void SetValue(string key, double value)
        {
            var def = _definitions.FirstOrDefault(d => d.Key == key);
            if (def != null)
            {
                value = Math.Max(def.Min, Math.Min(def.Max, value));
            }
            _properties[key] = value;
        }

        public Dictionary<string, double> GetAllValues()
        {
            return new Dictionary<string, double>(_properties);
        }

        public List<Story.Model.StatePropertyDefinition> GetDefinitions()
        {
            return _definitions;
        }
    }
}