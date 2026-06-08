using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using RoomFinishManager.Models;

namespace RoomFinishManager.Services;

public class RoomCollectorService
{
    private readonly RoomClassificationService _classificationService = new();

    public List<RoomFinishItem> CollectRooms(Document document)
    {
        var rooms = new FilteredElementCollector(document)
            .OfCategory(BuiltInCategory.OST_Rooms)
            .WhereElementIsNotElementType()
            .OfType<Room>()
            .Where(room => room.Area > 0)
            .OrderBy(room => room.Number)
            .ToList();

        var items = new List<RoomFinishItem>();

        foreach (Room room in rooms)
        {
            string roomNumber = room.Number ?? string.Empty;
            string roomName = room.Name ?? string.Empty;
            string floorFinish = ReadParameter(room, "Floor Finish");
            string wallFinish = ReadParameter(room, "Wall Finish");
            string ceilingFinish = ReadParameter(room, "Ceiling Finish");
            string baseFinish = ReadParameter(room, "Base Finish");
            string ceilingHeight = ReadParameter(room, "Ceiling Height");

            var item = new RoomFinishItem
            {
                RoomElementId = room.Id,
                RoomNumber = roomNumber,
                RoomName = roomName,
                Level = ReadLevelName(document, room),
                Area = room.Area,
                RoomType = _classificationService.ClassifyRoom(roomName),
                FloorFinish = floorFinish,
                WallFinish = wallFinish,
                CeilingFinish = ceilingFinish,
                BaseFinish = baseFinish,
                CeilingHeight = ceilingHeight
            };

            item.Status = GetStatus(item);
            items.Add(item);
        }

        return items;
    }

    private static string ReadLevelName(Document document, Room room)
    {
        Element? level = document.GetElement(room.LevelId);
        return level?.Name ?? string.Empty;
    }

    private static string ReadParameter(Room room, string parameterName)
    {
        Parameter? parameter = room.LookupParameter(parameterName);

        if (parameter is null || !parameter.HasValue)
        {
            return string.Empty;
        }

        string? valueString = parameter.AsValueString();
        if (!string.IsNullOrWhiteSpace(valueString))
        {
            return valueString;
        }

        string? textValue = parameter.AsString();
        if (!string.IsNullOrWhiteSpace(textValue))
        {
            return textValue;
        }

        return parameter.StorageType switch
        {
            StorageType.Double => parameter.AsDouble().ToString("0.##"),
            StorageType.Integer => parameter.AsInteger().ToString(),
            StorageType.ElementId => parameter.AsElementId().Value.ToString(),
            _ => string.Empty
        };
    }

    private static string GetStatus(RoomFinishItem item)
    {
        bool hasBasicRoomData = !string.IsNullOrWhiteSpace(item.RoomNumber)
            && !string.IsNullOrWhiteSpace(item.RoomName)
            && item.Area > 0;

        bool hasSomeFinishData = !string.IsNullOrWhiteSpace(item.FloorFinish)
            || !string.IsNullOrWhiteSpace(item.WallFinish)
            || !string.IsNullOrWhiteSpace(item.CeilingFinish)
            || !string.IsNullOrWhiteSpace(item.BaseFinish)
            || !string.IsNullOrWhiteSpace(item.CeilingHeight);

        return hasBasicRoomData && hasSomeFinishData ? "OK" : "Missing Data";
    }
}
