using System.Text.Json;
using System.Text.Json.Serialization;
using Story.Model;

namespace Story.Persistence
{
    public static class StorySerializer
    {
        private static JsonSerializerOptions GetOptions()
        {
            return new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
            };
        }

        public static string Serialize(StoryDefinition story)
        {
            return JsonSerializer.Serialize(story, GetOptions());
        }

        public static StoryDefinition? Deserialize(string json)
        {
            return JsonSerializer.Deserialize<StoryDefinition>(json, GetOptions());
        }
    }
}