using System.IO.Compression;
using Story.Model;

namespace Story.Persistence
{
    public static class StoryRepository
    {
        public static StoryDefinition LoadFromZip(string zipPath)
        {
            using var archive = ZipFile.OpenRead(zipPath);
            var entry = archive.GetEntry("story.json")
                ?? throw new FileNotFoundException("story.json not found in archive");

            using var stream = entry.Open();
            using var reader = new StreamReader(stream);
            string json = reader.ReadToEnd();

            return StorySerializer.Deserialize(json)
                ?? throw new InvalidDataException("Failed to deserialize story.json");
        }

        public static void SaveToZip(StoryDefinition story, string zipPath, string? tempFolder = null)
        {
            if (File.Exists(zipPath))
                File.Delete(zipPath);

            using var archive = ZipFile.Open(zipPath, ZipArchiveMode.Create);

            // Salvează story.json
            var entry = archive.CreateEntry("story.json");
            using (var stream = entry.Open())
            using (var writer = new StreamWriter(stream))
            {
                writer.Write(StorySerializer.Serialize(story));
            }

            // Copiază imaginile dacă există folder temporar
            if (tempFolder != null && Directory.Exists(tempFolder))
            {
                string imagesFolder = Path.Combine(tempFolder, "images");
                if (Directory.Exists(imagesFolder))
                {
                    foreach (var file in Directory.GetFiles(imagesFolder))
                    {
                        string entryName = "images/" + Path.GetFileName(file);
                        archive.CreateEntryFromFile(file, entryName);
                    }
                }
            }
        }

        public static void ExtractToFolder(string zipPath, string targetFolder)
        {
            if (Directory.Exists(targetFolder))
                Directory.Delete(targetFolder, true);
            ZipFile.ExtractToDirectory(zipPath, targetFolder);
        }

        public static StoryDefinition LoadFromFolder(string folder)
        {
            string jsonPath = Path.Combine(folder, "story.json");
            string json = File.ReadAllText(jsonPath);
            return StorySerializer.Deserialize(json)
                ?? throw new InvalidDataException("Failed to deserialize story.json");
        }

        public static void SaveToFolder(StoryDefinition story, string folder)
        {
            Directory.CreateDirectory(folder);
            string jsonPath = Path.Combine(folder, "story.json");
            File.WriteAllText(jsonPath, StorySerializer.Serialize(story));
        }
    }
}