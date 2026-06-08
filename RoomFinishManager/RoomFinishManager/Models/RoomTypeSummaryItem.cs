namespace RoomFinishManager.Models;

public class RoomTypeSummaryItem
{
    public string Name { get; set; } = string.Empty;

    public int Count { get; set; }

    public string Color { get; set; } = "#9CA3AF";

    public int Total { get; set; } = 1;

    public double Percentage => Total <= 0
        ? 0
        : Count * 100.0 / Total;

    public string LegendText
    {
        get
        {
            string roomWord = Count == 1 ? "room" : "rooms";
            return $"{Name}: {Count} {roomWord} ({Percentage:0.0}%)";
        }
    }
}
