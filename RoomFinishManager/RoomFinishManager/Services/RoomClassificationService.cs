namespace RoomFinishManager.Services;

public class RoomClassificationService
{
    public string ClassifyRoom(string roomName)
    {
        string name = roomName.ToLowerInvariant();

        if (ContainsAny(name, "bathroom", "bath", "toilet", "wc"))
        {
            return "Bathroom";
        }

        if (ContainsAny(name, "kitchen", "pantry"))
        {
            return "Kitchen";
        }

        if (name.Contains("office"))
        {
            return "Office";
        }

        if (ContainsAny(name, "lobby", "reception"))
        {
            return "Lobby";
        }

        if (name.Contains("bedroom"))
        {
            return "Bedroom";
        }

        if (ContainsAny(name, "storage", "store"))
        {
            return "Storage";
        }

        return "Needs Review";
    }

    private static bool ContainsAny(string text, params string[] words)
    {
        foreach (string word in words)
        {
            if (text.Contains(word))
            {
                return true;
            }
        }

        return false;
    }
}
