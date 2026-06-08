using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using RoomFinishManager.Models;

namespace RoomFinishManager.Services;

public class GeminiService
{
    private static readonly HttpClient HttpClient = new();

    public async Task<FinishRule> GenerateFinishRuleAsync(string userInstruction)
    {
        string? apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("GEMINI_API_KEY is missing. Add it as an environment variable and restart Revit.");
        }

        string prompt = BuildPrompt(userInstruction);
        string requestJson = JsonSerializer.Serialize(new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json"
            }
        });

        string requestUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={Uri.EscapeDataString(apiKey)}";
        using StringContent content = new(requestJson, Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await HttpClient.PostAsync(requestUrl, content);
        string responseText = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            string statusCode = ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture);
            throw new InvalidOperationException($"Gemini request failed with status {statusCode}. Check the API key, quota, and internet connection.");
        }

        string finishRuleJson = ReadGeneratedText(responseText);
        return ParseFinishRule(finishRuleJson);
    }

    private static string BuildPrompt(string userInstruction)
    {
        return
            "You are helping fill Revit room finish schedule fields. " +
            "Return JSON only. Do not include markdown, comments, explanations, or extra fields. " +
            "Use exactly these camelCase property names: " +
            "roomType, floorFinish, wallFinish, ceilingFinish, baseFinish, ceilingHeight, reason. " +
            "If the user does not mention a value, choose a reasonable concise finish value. " +
            "For roomType use Bathroom, Kitchen, Office, Lobby, Storage, Bedroom, or Needs Review. " +
            "User instruction: " + userInstruction;
    }

    private static string ReadGeneratedText(string responseText)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(responseText);
            JsonElement root = document.RootElement;
            JsonElement textElement = root
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text");

            return textElement.GetString() ?? string.Empty;
        }
        catch (Exception exception) when (exception is KeyNotFoundException or InvalidOperationException or JsonException or ArgumentOutOfRangeException)
        {
            throw new InvalidOperationException("Gemini returned an unexpected response format.");
        }
    }

    private static FinishRule ParseFinishRule(string finishRuleJson)
    {
        string cleanedJson = CleanJsonText(finishRuleJson);

        try
        {
            using JsonDocument document = JsonDocument.Parse(cleanedJson);
            JsonElement root = document.RootElement;

            return new FinishRule
            {
                RoomType = ReadOptionalString(root, "roomType"),
                FloorFinish = ReadString(root, "floorFinish"),
                WallFinish = ReadString(root, "wallFinish"),
                CeilingFinish = ReadString(root, "ceilingFinish"),
                BaseFinish = ReadString(root, "baseFinish"),
                CeilingHeight = ReadString(root, "ceilingHeight"),
                Reason = ReadOptionalString(root, "reason")
            };
        }
        catch (JsonException)
        {
            throw new InvalidOperationException("Gemini did not return valid JSON finish data.");
        }
    }

    private static string CleanJsonText(string text)
    {
        string cleanedText = text.Trim();

        if (cleanedText.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
        {
            cleanedText = cleanedText[7..].Trim();
        }
        else if (cleanedText.StartsWith("```", StringComparison.OrdinalIgnoreCase))
        {
            cleanedText = cleanedText[3..].Trim();
        }

        if (cleanedText.EndsWith("```", StringComparison.OrdinalIgnoreCase))
        {
            cleanedText = cleanedText[..^3].Trim();
        }

        return cleanedText;
    }

    private static string ReadString(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out JsonElement property))
        {
            throw new InvalidOperationException($"Gemini JSON is missing '{propertyName}'.");
        }

        return property.GetString() ?? string.Empty;
    }

    private static string ReadOptionalString(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out JsonElement property))
        {
            return string.Empty;
        }

        return property.GetString() ?? string.Empty;
    }
}
