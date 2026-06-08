using RoomFinishManager.Models;
using System.IO;
using System.Text.Json;

namespace RoomFinishManager.Services;

public class FinishTemplateService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public List<FinishTemplate> GetBuiltInTemplates()
    {
        return
        [
            new FinishTemplate
            {
                Name = "Bathroom",
                DisplayName = "🛁 Bathroom",
                FloorFinish = "Ceramic Tile",
                WallFinish = "Ceramic Tile",
                CeilingFinish = "Moisture Resistant Gypsum Board",
                BaseFinish = "Tile Skirting",
                CeilingHeight = "2.70"
            },
            new FinishTemplate
            {
                Name = "Kitchen",
                DisplayName = "🍽 Kitchen",
                FloorFinish = "Anti-slip Ceramic Tile",
                WallFinish = "Washable Paint",
                CeilingFinish = "Gypsum Board",
                BaseFinish = "Tile Skirting",
                CeilingHeight = "2.70"
            },
            new FinishTemplate
            {
                Name = "Office",
                DisplayName = "💼 Office",
                FloorFinish = "Vinyl Flooring",
                WallFinish = "Paint",
                CeilingFinish = "Acoustic Ceiling",
                BaseFinish = "Vinyl Skirting",
                CeilingHeight = "2.80"
            },
            new FinishTemplate
            {
                Name = "Lobby",
                DisplayName = "🏛 Lobby",
                FloorFinish = "Marble",
                WallFinish = "Stone Cladding",
                CeilingFinish = "Gypsum Board",
                BaseFinish = "Marble Skirting",
                CeilingHeight = "3.20"
            },
            new FinishTemplate
            {
                Name = "Storage",
                DisplayName = "📦 Storage",
                FloorFinish = "Epoxy",
                WallFinish = "Paint",
                CeilingFinish = "Exposed Ceiling",
                BaseFinish = "Cement Skirting",
                CeilingHeight = "2.70"
            }
        ];
    }

    public List<FinishTemplate> LoadCustomTemplates()
    {
        string filePath = GetTemplateFilePath();

        if (!File.Exists(filePath))
        {
            return [];
        }

        try
        {
            string json = File.ReadAllText(filePath);
            List<FinishTemplate>? templates = JsonSerializer.Deserialize<List<FinishTemplate>>(json);
            return templates ?? [];
        }
        catch
        {
            return [];
        }
    }

    public void SaveCustomTemplate(FinishTemplate template)
    {
        List<FinishTemplate> templates = LoadCustomTemplates();
        FinishTemplate? existingTemplate = templates.FirstOrDefault(
            item => string.Equals(item.Name, template.Name, StringComparison.OrdinalIgnoreCase));

        if (existingTemplate is not null)
        {
            templates.Remove(existingTemplate);
        }

        templates.Add(template);

        string directoryPath = Path.GetDirectoryName(GetTemplateFilePath()) ?? string.Empty;
        Directory.CreateDirectory(directoryPath);

        string json = JsonSerializer.Serialize(templates, JsonOptions);
        File.WriteAllText(GetTemplateFilePath(), json);
    }

    private static string GetTemplateFilePath()
    {
        string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appDataPath, "RoomFinishManager", "custom-finish-templates.json");
    }
}
