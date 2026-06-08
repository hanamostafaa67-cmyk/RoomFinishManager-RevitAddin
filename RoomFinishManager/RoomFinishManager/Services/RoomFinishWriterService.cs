using System.Globalization;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using RoomFinishManager.Models;

namespace RoomFinishManager.Services;

public class RoomFinishWriterService
{
    private static readonly string[] FinishParameterNames =
    [
        "Floor Finish",
        "Wall Finish",
        "Ceiling Finish",
        "Base Finish",
        "Ceiling Height"
    ];

    public RoomFinishWriterResult ApplyRoomFinishes(Document document, IEnumerable<RoomFinishItem> roomItems)
    {
        var result = new RoomFinishWriterResult();
        var roomsToUpdate = roomItems.ToList();

        using var transaction = new Transaction(document, "Apply Room Finishes");
        transaction.Start();

        foreach (RoomFinishItem item in roomsToUpdate)
        {
            result.RoomsProcessed++;

            Element? element = document.GetElement(item.RoomElementId);
            if (element is not Room room)
            {
                result.Warnings.Add($"Room {item.RoomNumber}: original room element was not found.");
                continue;
            }

            WriteParameter(room, "Floor Finish", item.FloorFinish, result, item);
            WriteParameter(room, "Wall Finish", item.WallFinish, result, item);
            WriteParameter(room, "Ceiling Finish", item.CeilingFinish, result, item);
            WriteParameter(room, "Base Finish", item.BaseFinish, result, item);
            WriteParameter(room, "Ceiling Height", item.CeilingHeight, result, item);
        }

        transaction.Commit();

        return result;
    }

    private static void WriteParameter(
        Room room,
        string parameterName,
        string value,
        RoomFinishWriterResult result,
        RoomFinishItem item)
    {
        Parameter? parameter = room.LookupParameter(parameterName);

        if (parameter is null)
        {
            result.Warnings.Add($"{RoomLabel(item)}: missing parameter '{parameterName}'.");
            return;
        }

        if (parameter.IsReadOnly)
        {
            result.Warnings.Add($"{RoomLabel(item)}: parameter '{parameterName}' is read-only.");
            return;
        }

        bool wasSkipped = ShouldSkipBlankValue(parameter, value);
        if (wasSkipped)
        {
            return;
        }

        bool wasWritten = SetParameterValue(parameter, value, out string warningMessage);

        if (wasWritten)
        {
            result.ValuesWritten++;
        }
        else
        {
            result.Warnings.Add($"{RoomLabel(item)}: could not write '{parameterName}'. {warningMessage}");
        }
    }

    private static bool SetParameterValue(Parameter parameter, string value, out string warningMessage)
    {
        warningMessage = string.Empty;

        switch (parameter.StorageType)
        {
            case StorageType.String:
                return parameter.Set(value ?? string.Empty);

            case StorageType.Double:
                if (TryParseLengthToInternalUnits(value, out double internalValue))
                {
                    return parameter.Set(internalValue);
                }

                warningMessage = "Enter a length like 2.70, 2.70 m, 270 cm, or 2700 mm.";
                return false;

            case StorageType.Integer:
                if (int.TryParse(value, out int integerValue))
                {
                    return parameter.Set(integerValue);
                }

                warningMessage = "Enter a whole number.";
                return false;

            case StorageType.ElementId:
            case StorageType.None:
            default:
                warningMessage = "This parameter storage type is not supported.";
                return false;
        }
    }

    private static bool ShouldSkipBlankValue(Parameter parameter, string value)
    {
        return parameter.StorageType == StorageType.Double
            && string.IsNullOrWhiteSpace(value);
    }

    private static bool TryParseLengthToInternalUnits(string value, out double internalValue)
    {
        internalValue = 0;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        Match match = Regex.Match(
            value.Trim(),
            @"^\s*(?<number>[+-]?\d+(?:[.,]\d+)?)\s*(?<unit>m|cm|mm)?\s*$",
            RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            return false;
        }

        string numberText = match.Groups["number"].Value.Replace(',', '.');
        if (!double.TryParse(numberText, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsedValue))
        {
            return false;
        }

        string unitText = match.Groups["unit"].Value.ToLowerInvariant();

        ForgeTypeId unitTypeId = unitText switch
        {
            "cm" => UnitTypeId.Centimeters,
            "mm" => UnitTypeId.Millimeters,
            _ => UnitTypeId.Meters
        };

        internalValue = UnitUtils.ConvertToInternalUnits(parsedValue, unitTypeId);
        return true;
    }

    private static string RoomLabel(RoomFinishItem item)
    {
        if (!string.IsNullOrWhiteSpace(item.RoomNumber))
        {
            return $"Room {item.RoomNumber}";
        }

        if (!string.IsNullOrWhiteSpace(item.RoomName))
        {
            return $"Room {item.RoomName}";
        }

        return "Room";
    }
}

public class RoomFinishWriterResult
{
    public int RoomsProcessed { get; set; }

    public int ValuesWritten { get; set; }

    public List<string> Warnings { get; } = new();
}
