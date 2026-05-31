using System;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using StoryEngine.Core.Engine;
using StoryEngine.Core.Model;

namespace StoryEngine.Core.Persistence
{
    public static class StoryPersistenceManager
    {
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

       
        public static StoryDefinition LoadStoryFromZip(string zipPath, string targetExtractPath)
        {
            if (!File.Exists(zipPath))
                throw new FileNotFoundException($"Arhiva poveștii nu a fost găsită la calea: {zipPath}");

            
            if (Directory.Exists(targetExtractPath))
            {
                Directory.Delete(targetExtractPath, true);
            }
            Directory.CreateDirectory(targetExtractPath);

            
            ZipFile.ExtractToDirectory(zipPath, targetExtractPath);

            string jsonFilePath = Path.Combine(targetExtractPath, "story.json");
            if (!File.Exists(jsonFilePath))
                throw new SamlException($"Fișierul 'story.json' lipsește din arhiva poveștii.");

            string jsonContent = File.ReadAllText(jsonFilePath);
            var story = JsonSerializer.Deserialize<StoryDefinition>(jsonContent, _jsonOptions);

            return story ?? throw new InvalidDataException("Fișierul story.json nu a putut fi deserializat.");
        }

        
        public static void SaveStoryToZip(string zipPath, string sourceFolder)
        {
            if (File.Exists(zipPath))
            {
                File.Delete(zipPath);
            }

            ZipFile.CreateFromDirectory(sourceFolder, zipPath);
        }

        
        public static void SaveStoryJson(string filePath, StoryDefinition story)
        {
            string jsonContent = JsonSerializer.Serialize(story, _jsonOptions);
            File.WriteAllText(filePath, jsonContent);
        }

       
        public static void SaveProgress(string filePath, GameState state)
        {
            string jsonContent = JsonSerializer.Serialize(state, _jsonOptions);
            File.WriteAllText(filePath, jsonContent);
        }

       
        public static GameState LoadProgress(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Fișierul de salvare nu există la calea: {filePath}");

            string jsonContent = File.ReadAllText(filePath);
            var state = JsonSerializer.Deserialize<GameState>(jsonContent, _jsonOptions);

            return state ?? throw new InvalidDataException("Fișierul de salvare este corupt sau invalid.");
        }
    }

    
    public class SamlException : Exception
    {
        public SamlException(string message) : base(message) { }
    }
}