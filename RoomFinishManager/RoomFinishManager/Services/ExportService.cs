using System.Globalization;
using System.IO;
using System.Text;
using RoomFinishManager.Models;

namespace RoomFinishManager.Services;

public class ExportService
{
    public void ExportRoomsToCsv(string filePath, IEnumerable<RoomFinishItem> rooms)
    {
        var csvBuilder = new StringBuilder();

        csvBuilder.AppendLine("Status,Room Number,Room Name,Level,Area,Room Type,Floor Finish,Wall Finish,Ceiling Finish,Base Finish,Ceiling Height");

        foreach (RoomFinishItem room in rooms)
        {
            string line = string.Join(",",
                EscapeCsv(room.Status),
                EscapeCsv(room.RoomNumber),
                EscapeCsv(room.RoomName),
                EscapeCsv(room.Level),
                EscapeCsv(room.Area.ToString("0.##", CultureInfo.InvariantCulture)),
                EscapeCsv(room.RoomType),
                EscapeCsv(room.FloorFinish),
                EscapeCsv(room.WallFinish),
                EscapeCsv(room.CeilingFinish),
                EscapeCsv(room.BaseFinish),
                EscapeCsv(room.CeilingHeight));

            csvBuilder.AppendLine(line);
        }

        File.WriteAllText(filePath, csvBuilder.ToString(), Encoding.UTF8);
    }

    public void ExportSummaryReport(string filePath, IEnumerable<RoomFinishItem> allRooms, IEnumerable<RoomFinishItem> visibleRooms)
    {
        List<RoomFinishItem> allRoomList = allRooms.ToList();
        List<RoomFinishItem> visibleRoomList = visibleRooms.ToList();

        var reportBuilder = new StringBuilder();
        reportBuilder.AppendLine("RoomFinish Manager");
        reportBuilder.AppendLine("------------------");
        reportBuilder.AppendLine($"Date/time of export: {DateTime.Now:yyyy-MM-dd HH:mm}");
        reportBuilder.AppendLine($"Total rooms: {allRoomList.Count}");
        reportBuilder.AppendLine($"Visible rooms: {visibleRoomList.Count}");
        reportBuilder.AppendLine($"OK rooms: {allRoomList.Count(room => room.Status == "OK")}");
        reportBuilder.AppendLine($"Missing Data rooms: {allRoomList.Count(room => room.Status == "Missing Data")}");
        reportBuilder.AppendLine($"Needs Review rooms: {allRoomList.Count(room => room.RoomType == "Needs Review")}");
        reportBuilder.AppendLine();

        reportBuilder.AppendLine("Count by Room Type:");
        foreach (IGrouping<string, RoomFinishItem> group in allRoomList
                     .GroupBy(room => string.IsNullOrWhiteSpace(room.RoomType) ? "Unclassified" : room.RoomType)
                     .OrderBy(group => group.Key))
        {
            reportBuilder.AppendLine($"- {group.Key}: {group.Count()}");
        }

        reportBuilder.AppendLine();
        reportBuilder.AppendLine("Count by Level:");
        foreach (IGrouping<string, RoomFinishItem> group in allRoomList
                     .GroupBy(room => string.IsNullOrWhiteSpace(room.Level) ? "No Level" : room.Level)
                     .OrderBy(group => group.Key))
        {
            reportBuilder.AppendLine($"- {group.Key}: {group.Count()}");
        }

        reportBuilder.AppendLine();
        reportBuilder.AppendLine("Visible Chart Counts - Room Type:");
        foreach (IGrouping<string, RoomFinishItem> group in visibleRoomList
                     .GroupBy(room => string.IsNullOrWhiteSpace(room.RoomType) ? "Unclassified" : room.RoomType)
                     .OrderBy(group => group.Key))
        {
            reportBuilder.AppendLine($"- {group.Key}: {group.Count()}");
        }

        reportBuilder.AppendLine();
        reportBuilder.AppendLine("Visible Chart Counts - Status:");
        foreach (string statusName in new[] { "OK", "Missing Data", "Needs Review" })
        {
            reportBuilder.AppendLine($"- {statusName}: {visibleRoomList.Count(room => GetChartStatus(room) == statusName)}");
        }

        reportBuilder.AppendLine();
        reportBuilder.AppendLine("Rooms Missing Data:");
        List<string> missingLines = allRoomList
            .Where(RoomHasMissingFinishData)
            .Select(room => $"- {RoomLabel(room)} is missing {BuildMissingFieldList(room)}")
            .ToList();

        if (missingLines.Count == 0)
        {
            reportBuilder.AppendLine("- No missing finish data found.");
        }
        else
        {
            foreach (string line in missingLines)
            {
                reportBuilder.AppendLine(line);
            }
        }

        reportBuilder.AppendLine();
        reportBuilder.AppendLine("This report was generated from RoomFinish Manager before final Apply to Revit confirmation.");

        File.WriteAllText(filePath, reportBuilder.ToString(), Encoding.UTF8);
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }

    private static bool RoomHasMissingFinishData(RoomFinishItem room)
    {
        return string.IsNullOrWhiteSpace(room.FloorFinish)
            || string.IsNullOrWhiteSpace(room.WallFinish)
            || string.IsNullOrWhiteSpace(room.CeilingFinish)
            || string.IsNullOrWhiteSpace(room.BaseFinish)
            || string.IsNullOrWhiteSpace(room.CeilingHeight);
    }

    private static string BuildMissingFieldList(RoomFinishItem room)
    {
        var missingFields = new List<string>();

        if (string.IsNullOrWhiteSpace(room.FloorFinish))
        {
            missingFields.Add("floor");
        }

        if (string.IsNullOrWhiteSpace(room.WallFinish))
        {
            missingFields.Add("wall");
        }

        if (string.IsNullOrWhiteSpace(room.CeilingFinish))
        {
            missingFields.Add("ceiling");
        }

        if (string.IsNullOrWhiteSpace(room.BaseFinish))
        {
            missingFields.Add("base");
        }

        if (string.IsNullOrWhiteSpace(room.CeilingHeight))
        {
            missingFields.Add("ceiling height");
        }

        return string.Join(", ", missingFields);
    }

    private static string RoomLabel(RoomFinishItem room)
    {
        if (!string.IsNullOrWhiteSpace(room.RoomNumber))
        {
            return $"Room {room.RoomNumber}";
        }

        if (!string.IsNullOrWhiteSpace(room.RoomName))
        {
            return $"Room {room.RoomName}";
        }

        return "Unnamed room";
    }

    private static string GetChartStatus(RoomFinishItem room)
    {
        if (room.Status == "OK")
        {
            return "OK";
        }

        return room.RoomType == "Needs Review"
            ? "Needs Review"
            : "Missing Data";
    }
}
