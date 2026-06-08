using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Windows.Input;
using System.Windows.Data;
using Autodesk.Revit.DB;
using RoomFinishManager.Models;
using RoomFinishManager.Services;

namespace RoomFinishManager.ViewModels;

public class RoomFinishViewModel : ViewModelBase
{
    private readonly Document _document;
    private readonly RoomCollectorService _roomCollectorService = new();
    private readonly RoomFinishWriterService _roomFinishWriterService = new();
    private readonly FinishTemplateService _finishTemplateService = new();
    private readonly GeminiService _geminiService = new();
    private readonly ExportService _exportService = new();
    private FinishTemplate? _selectedTemplate;
    private string _summaryText = "Click Scan Rooms to collect placed Revit rooms.";
    private bool _summaryHasWarnings;
    private string _aiInstruction = string.Empty;
    private string _aiStatusText = "Generate an AI suggestion to preview values before applying them to selected table rows.";
    private FinishRule? _aiRecommendation;
    private string _aiPreviewRoomType = string.Empty;
    private string _aiPreviewFloorFinish = string.Empty;
    private string _aiPreviewWallFinish = string.Empty;
    private string _aiPreviewCeilingFinish = string.Empty;
    private string _aiPreviewBaseFinish = string.Empty;
    private string _aiPreviewCeilingHeight = string.Empty;
    private string _aiPreviewReason = string.Empty;
    private string _selectedLevel = "All Levels";
    private string _selectedStatus = "All Statuses";
    private string _selectedRoomType = "All Room Types";
    private string _customTemplateName = string.Empty;
    private int _totalRoomsCount;
    private int _okCount;
    private int _missingDataCount;
    private int _needsReviewCount;
    private int _bathroomCount;
    private int _kitchenCount;
    private int _officeCount;
    private int _selectedRoomsCount;
    private bool _isUpdatingRoomStatus;

    public RoomFinishViewModel(Document document)
    {
        _document = document;
        RoomsView = CollectionViewSource.GetDefaultView(Rooms);
        RoomsView.Filter = RoomMatchesFilters;
        LoadTemplates();
        ScanRoomsCommand = new RelayCommand(_ => ScanRooms());
        ApplyToRevitCommand = new RelayCommand(_ => ApplyToRevit());
    }

    public ObservableCollection<RoomFinishItem> Rooms { get; } = new();

    public ICollectionView RoomsView { get; }

    public ObservableCollection<FinishTemplate> Templates { get; } = new();

    public ObservableCollection<string> LevelOptions { get; } = new() { "All Levels" };

    public ObservableCollection<string> StatusOptions { get; } = new()
    {
        "All Statuses",
        "OK",
        "Missing Data",
        "Needs Review"
    };

    public ObservableCollection<string> RoomTypeOptions { get; } = new()
    {
        "All Room Types",
        "Bathroom",
        "Kitchen",
        "Office",
        "Lobby",
        "Storage",
        "Bedroom",
        "Corridor",
        "Meeting Room",
        "Classroom",
        "Other",
        "Needs Review"
    };

    public ObservableCollection<string> RoomTypeEditOptions { get; } = new()
    {
        "Needs Review",
        "Bathroom",
        "Kitchen",
        "Office",
        "Lobby",
        "Storage",
        "Bedroom",
        "Corridor",
        "Meeting Room",
        "Classroom",
        "Other"
    };

    public ObservableCollection<RoomTypeSummaryItem> RoomTypeSummary { get; } = new();

    public ObservableCollection<RoomTypeSummaryItem> RoomTypeChartItems { get; } = new();

    public ObservableCollection<RoomTypeSummaryItem> StatusChartItems { get; } = new();

    public ICommand ScanRoomsCommand { get; }

    public ICommand ApplyToRevitCommand { get; }

    public FinishTemplate? SelectedTemplate
    {
        get => _selectedTemplate;
        set
        {
            _selectedTemplate = value;
            OnPropertyChanged();
        }
    }

    public string SummaryText
    {
        get => _summaryText;
        set
        {
            _summaryText = value;
            OnPropertyChanged();
        }
    }

    public bool SummaryHasWarnings
    {
        get => _summaryHasWarnings;
        set
        {
            _summaryHasWarnings = value;
            OnPropertyChanged();
        }
    }

    public string AiInstruction
    {
        get => _aiInstruction;
        set
        {
            _aiInstruction = value;
            OnPropertyChanged();
        }
    }

    public string AiStatusText
    {
        get => _aiStatusText;
        set
        {
            _aiStatusText = value;
            OnPropertyChanged();
        }
    }

    public string SelectedLevel
    {
        get => _selectedLevel;
        set
        {
            _selectedLevel = value;
            OnPropertyChanged();
            RoomsView.Refresh();
            UpdateRoomTypeSummary();
        }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            _selectedStatus = value;
            OnPropertyChanged();
            RoomsView.Refresh();
            UpdateRoomTypeSummary();
        }
    }

    public string SelectedRoomType
    {
        get => _selectedRoomType;
        set
        {
            _selectedRoomType = value;
            OnPropertyChanged();
            RoomsView.Refresh();
            UpdateRoomTypeSummary();
        }
    }

    public string CustomTemplateName
    {
        get => _customTemplateName;
        set
        {
            _customTemplateName = value;
            OnPropertyChanged();
        }
    }

    public int TotalRoomsCount
    {
        get => _totalRoomsCount;
        set
        {
            _totalRoomsCount = value;
            OnPropertyChanged();
        }
    }

    public int OkCount
    {
        get => _okCount;
        set
        {
            _okCount = value;
            OnPropertyChanged();
        }
    }

    public int MissingDataCount
    {
        get => _missingDataCount;
        set
        {
            _missingDataCount = value;
            OnPropertyChanged();
        }
    }

    public int NeedsReviewCount
    {
        get => _needsReviewCount;
        set
        {
            _needsReviewCount = value;
            OnPropertyChanged();
        }
    }

    public int BathroomCount
    {
        get => _bathroomCount;
        set
        {
            _bathroomCount = value;
            OnPropertyChanged();
        }
    }

    public int KitchenCount
    {
        get => _kitchenCount;
        set
        {
            _kitchenCount = value;
            OnPropertyChanged();
        }
    }

    public int OfficeCount
    {
        get => _officeCount;
        set
        {
            _officeCount = value;
            OnPropertyChanged();
        }
    }

    public int SelectedRoomsCount
    {
        get => _selectedRoomsCount;
        set
        {
            _selectedRoomsCount = value;
            OnPropertyChanged();
        }
    }

    public string AiPreviewRoomType
    {
        get => _aiPreviewRoomType;
        set
        {
            _aiPreviewRoomType = value;
            OnPropertyChanged();
        }
    }

    public string AiPreviewFloorFinish
    {
        get => _aiPreviewFloorFinish;
        set
        {
            _aiPreviewFloorFinish = value;
            OnPropertyChanged();
        }
    }

    public string AiPreviewWallFinish
    {
        get => _aiPreviewWallFinish;
        set
        {
            _aiPreviewWallFinish = value;
            OnPropertyChanged();
        }
    }

    public string AiPreviewCeilingFinish
    {
        get => _aiPreviewCeilingFinish;
        set
        {
            _aiPreviewCeilingFinish = value;
            OnPropertyChanged();
        }
    }

    public string AiPreviewBaseFinish
    {
        get => _aiPreviewBaseFinish;
        set
        {
            _aiPreviewBaseFinish = value;
            OnPropertyChanged();
        }
    }

    public string AiPreviewCeilingHeight
    {
        get => _aiPreviewCeilingHeight;
        set
        {
            _aiPreviewCeilingHeight = value;
            OnPropertyChanged();
        }
    }

    public string AiPreviewReason
    {
        get => _aiPreviewReason;
        set
        {
            _aiPreviewReason = value;
            OnPropertyChanged();
        }
    }

    private void LoadTemplates()
    {
        Templates.Clear();

        List<FinishTemplate> templates = _finishTemplateService.GetBuiltInTemplates();
        templates.AddRange(_finishTemplateService.LoadCustomTemplates());

        foreach (FinishTemplate template in templates)
        {
            if (string.IsNullOrWhiteSpace(template.DisplayName))
            {
                template.DisplayName = template.Name;
            }

            Templates.Add(template);
        }

        SelectedTemplate = Templates.FirstOrDefault();
        UpdateRoomTypeSummary();
    }

    private void ScanRooms()
    {
        Rooms.Clear();

        List<RoomFinishItem> collectedRooms = _roomCollectorService.CollectRooms(_document);

        foreach (RoomFinishItem room in collectedRooms)
        {
            room.PropertyChanged += Room_PropertyChanged;
            Rooms.Add(room);
        }

        UpdateLevelOptions();
        RoomsView.Refresh();
        UpdateRoomTypeSummary();

        int missingDataCount = Rooms.Count(room => room.Status == "Missing Data");
        SummaryHasWarnings = missingDataCount > 0;
        SummaryText = $"Scanned {Rooms.Count} placed rooms. {missingDataCount} rooms need missing data review.";
    }

    public void ApplyTemplateToRooms(IEnumerable<RoomFinishItem> selectedRooms)
    {
        if (SelectedTemplate is null)
        {
            SummaryText = "Select a finish template first.";
            SummaryHasWarnings = false;
            return;
        }

        if (Rooms.Count == 0)
        {
            SummaryText = "No rooms to update. Click Scan Rooms first.";
            SummaryHasWarnings = false;
            return;
        }

        List<RoomFinishItem> roomsToUpdate = GetCheckedOrSelectedRooms(selectedRooms);

        if (roomsToUpdate.Count == 0)
        {
            SummaryText = "Please check or select one or more rooms before applying a template.";
            SummaryHasWarnings = true;
            return;
        }

        int updatedCount = 0;

        foreach (RoomFinishItem room in roomsToUpdate)
        {
            room.FloorFinish = SelectedTemplate.FloorFinish;
            room.WallFinish = SelectedTemplate.WallFinish;
            room.CeilingFinish = SelectedTemplate.CeilingFinish;
            room.BaseFinish = SelectedTemplate.BaseFinish;
            room.CeilingHeight = SelectedTemplate.CeilingHeight;
            SetRoomTypeFromTemplate(room, SelectedTemplate.Name);
            UpdateRoomStatus(room);
            updatedCount++;
        }

        UpdateRoomTypeSummary();
        SummaryHasWarnings = false;
        SummaryText = $"Applied {SelectedTemplate.Name} template to {updatedCount} checked/selected rooms in the table. Click Apply to Revit to write changes.";
    }

    public void SaveCustomTemplateFromRooms(IEnumerable<RoomFinishItem> selectedRooms)
    {
        List<RoomFinishItem> roomsToRead = selectedRooms.ToList();

        if (string.IsNullOrWhiteSpace(CustomTemplateName))
        {
            SummaryHasWarnings = true;
            SummaryText = "Enter a custom template name first.";
            return;
        }

        if (roomsToRead.Count == 0)
        {
            SummaryHasWarnings = true;
            SummaryText = "Select one room with the finish values you want to save as a template.";
            return;
        }

        RoomFinishItem sourceRoom = roomsToRead[0];
        var template = new FinishTemplate
        {
            Name = CustomTemplateName.Trim(),
            DisplayName = $"Custom {CustomTemplateName.Trim()}",
            FloorFinish = sourceRoom.FloorFinish,
            WallFinish = sourceRoom.WallFinish,
            CeilingFinish = sourceRoom.CeilingFinish,
            BaseFinish = sourceRoom.BaseFinish,
            CeilingHeight = sourceRoom.CeilingHeight
        };

        _finishTemplateService.SaveCustomTemplate(template);
        LoadTemplates();
        SelectedTemplate = Templates.FirstOrDefault(
            item => string.Equals(item.Name, template.Name, StringComparison.OrdinalIgnoreCase));

        SummaryHasWarnings = false;
        SummaryText = $"Saved custom template '{template.Name}'.";
    }

    public void ReloadCustomTemplates()
    {
        string? selectedTemplateName = SelectedTemplate?.Name;
        LoadTemplates();
        SelectedTemplate = Templates.FirstOrDefault(
            item => string.Equals(item.Name, selectedTemplateName, StringComparison.OrdinalIgnoreCase))
            ?? Templates.FirstOrDefault();

        SummaryHasWarnings = false;
        SummaryText = "Reloaded built-in and custom finish templates.";
    }

    public async Task GenerateAiSuggestionAsync(IEnumerable<RoomFinishItem> selectedRooms)
    {
        List<RoomFinishItem> selectedRoomList = selectedRooms.ToList();
        SelectedRoomsCount = selectedRoomList.Count;

        if (string.IsNullOrWhiteSpace(AiInstruction))
        {
            AiStatusText = "Enter an AI instruction first.";
            return;
        }

        try
        {
            AiStatusText = "Asking Gemini for a finish suggestion preview...";
            FinishRule finishRule = await _geminiService.GenerateFinishRuleAsync(AiInstruction);
            SetAiRecommendation(finishRule);
            AiStatusText = BuildAiPreviewMessage("Gemini AI suggestion is ready", finishRule, selectedRoomList);
        }
        catch (Exception exception) when (exception is InvalidOperationException or HttpRequestException or TaskCanceledException)
        {
            FinishRule fallbackRule = CreateFallbackFinishRule(AiInstruction);
            SetAiRecommendation(fallbackRule);
            AiStatusText = BuildAiPreviewMessage("Fallback AI used because Gemini is unavailable or quota-limited. Suggestion preview is ready", fallbackRule, selectedRoomList);
        }
    }

    public void ApplyAiSuggestionToRooms(IEnumerable<RoomFinishItem> selectedRooms)
    {
        List<RoomFinishItem> roomsToUpdate = GetCheckedOrSelectedRooms(selectedRooms);
        SelectedRoomsCount = roomsToUpdate.Count;

        if (roomsToUpdate.Count == 0)
        {
            AiStatusText = "Please check or select one or more rooms before applying the AI suggestion.";
            return;
        }

        if (_aiRecommendation is null)
        {
            AiStatusText = "Generate an AI suggestion first, then apply it to selected rooms.";
            return;
        }

        foreach (RoomFinishItem room in roomsToUpdate)
        {
            ApplyFinishRule(room, _aiRecommendation);
        }

        UpdateRoomTypeSummary();
        AiStatusText = BuildAppliedAiMessage(_aiRecommendation, roomsToUpdate);
    }

    public void MarkRoomTypeForRooms(IEnumerable<RoomFinishItem> selectedRooms, string roomType)
    {
        List<RoomFinishItem> roomsToUpdate = GetCheckedOrSelectedRooms(selectedRooms);

        if (roomsToUpdate.Count == 0)
        {
            SummaryHasWarnings = true;
            SummaryText = $"Please check or select one or more rooms before marking them as {roomType}.";
            return;
        }

        foreach (RoomFinishItem room in roomsToUpdate)
        {
            room.RoomType = roomType;
        }

        UpdateRoomTypeSummary();
        SummaryHasWarnings = false;
        SummaryText = $"Marked {roomsToUpdate.Count} checked/selected rooms as {roomType}. Finish values were not changed.";
    }

    public void SaveAiSuggestionAsTemplate()
    {
        if (_aiRecommendation is null)
        {
            AiStatusText = "Generate an AI suggestion first, then save it as a custom template.";
            return;
        }

        if (string.IsNullOrWhiteSpace(CustomTemplateName))
        {
            AiStatusText = "Enter a custom template name first, then save the AI suggestion.";
            return;
        }

        string templateName = CustomTemplateName.Trim();
        var template = new FinishTemplate
        {
            Name = templateName,
            DisplayName = $"Custom {templateName}",
            FloorFinish = _aiRecommendation.FloorFinish,
            WallFinish = _aiRecommendation.WallFinish,
            CeilingFinish = _aiRecommendation.CeilingFinish,
            BaseFinish = _aiRecommendation.BaseFinish,
            CeilingHeight = _aiRecommendation.CeilingHeight
        };

        _finishTemplateService.SaveCustomTemplate(template);
        LoadTemplates();
        SelectedTemplate = Templates.FirstOrDefault(
            item => string.Equals(item.Name, template.Name, StringComparison.OrdinalIgnoreCase));

        SummaryHasWarnings = false;
        SummaryText = $"AI suggestion saved as custom template: {templateName}.";
        AiStatusText = $"AI suggestion saved as custom template: {templateName}.";
    }

    public void ClearAiSuggestion()
    {
        _aiRecommendation = null;
        AiPreviewRoomType = string.Empty;
        AiPreviewFloorFinish = string.Empty;
        AiPreviewWallFinish = string.Empty;
        AiPreviewCeilingFinish = string.Empty;
        AiPreviewBaseFinish = string.Empty;
        AiPreviewCeilingHeight = string.Empty;
        AiPreviewReason = string.Empty;
        AiStatusText = string.Empty;
    }

    public void UpdateSelectedRoomsCount(IEnumerable<RoomFinishItem> selectedRooms)
    {
        SelectedRoomsCount = selectedRooms.Count();
    }

    public void ExplainMissingData()
    {
        List<RoomFinishItem> roomsNeedingReview = Rooms
            .Where(RoomHasMissingFinishData)
            .ToList();

        if (roomsNeedingReview.Count == 0)
        {
            AiStatusText = "No missing finish data found in the scanned rooms.";
            return;
        }

        List<string> explanations = roomsNeedingReview
            .Take(6)
            .Select(room => $"{RoomLabel(room)} is missing {BuildMissingFieldList(room)}")
            .ToList();

        string extraText = roomsNeedingReview.Count > 6
            ? $" Plus {roomsNeedingReview.Count - 6} more rooms."
            : string.Empty;

        AiStatusText = $"{roomsNeedingReview.Count} rooms need review: {string.Join(". ", explanations)}.{extraText}";
    }

    public void GenerateSummaryReport()
    {
        List<RoomFinishItem> visibleRooms = RoomsView.Cast<RoomFinishItem>().ToList();
        int roomsWithFinishValues = visibleRooms.Count(RoomHasAnyFinishData);

        AiStatusText =
            $"RoomFinish summary report: total visible rooms: {visibleRooms.Count}. " +
            $"OK rooms: {OkCount}. Missing data rooms: {MissingDataCount}. " +
            $"Room types: Bathroom {BathroomCount}, Kitchen {KitchenCount}, Office {OfficeCount}, Needs Review {NeedsReviewCount}. " +
            $"Visible level filter: {SelectedLevel}. Rooms with finish values: {roomsWithFinishValues}.";
    }

    public bool ExportVisibleRoomsToCsv(string filePath)
    {
        List<RoomFinishItem> visibleRooms = RoomsView.Cast<RoomFinishItem>().ToList();

        if (visibleRooms.Count == 0)
        {
            SummaryHasWarnings = true;
            SummaryText = "No visible rooms to export. Please scan rooms first.";
            return false;
        }

        _exportService.ExportRoomsToCsv(filePath, visibleRooms);
        SummaryHasWarnings = false;
        SummaryText = $"CSV exported successfully: {filePath}";
        return true;
    }

    public bool ExportSummaryReport(string filePath)
    {
        if (Rooms.Count == 0)
        {
            SummaryHasWarnings = true;
            SummaryText = "No scanned rooms to export. Please scan rooms first.";
            return false;
        }

        List<RoomFinishItem> visibleRooms = RoomsView.Cast<RoomFinishItem>().ToList();
        _exportService.ExportSummaryReport(filePath, Rooms, visibleRooms);
        SummaryHasWarnings = false;
        SummaryText = $"Summary exported successfully: {filePath}";
        return true;
    }

    private void ApplyToRevit()
    {
        if (Rooms.Count == 0)
        {
            SummaryText = "No rooms to apply. Click Scan Rooms first.";
            SummaryHasWarnings = true;
            return;
        }

        RoomFinishWriterResult result = _roomFinishWriterService.ApplyRoomFinishes(_document, Rooms);
        SummaryHasWarnings = result.Warnings.Count > 0;
        SummaryText = BuildApplySummary(result);
    }

    private static string BuildApplySummary(RoomFinishWriterResult result)
    {
        if (result.Warnings.Count == 0)
        {
            return $"Apply complete. Rooms processed: {result.RoomsProcessed}. Values written: {result.ValuesWritten}. Warnings/skipped parameters: 0.";
        }

        string visibleWarnings = string.Join(" ", result.Warnings.Take(5));
        string extraWarningText = result.Warnings.Count > 5
            ? $" Plus {result.Warnings.Count - 5} more warnings."
            : string.Empty;

        return $"Apply complete. Rooms processed: {result.RoomsProcessed}. Values written: {result.ValuesWritten}. Warnings/skipped parameters: {result.Warnings.Count}. {visibleWarnings}{extraWarningText}";
    }

    private bool RoomMatchesFilters(object item)
    {
        if (item is not RoomFinishItem room)
        {
            return false;
        }

        bool matchesLevel = SelectedLevel == "All Levels"
            || string.Equals(room.Level, SelectedLevel, StringComparison.OrdinalIgnoreCase);

        bool matchesStatus = SelectedStatus == "All Statuses"
            || string.Equals(room.Status, SelectedStatus, StringComparison.OrdinalIgnoreCase)
            || (SelectedStatus == "Needs Review"
                && string.Equals(room.RoomType, "Needs Review", StringComparison.OrdinalIgnoreCase));

        bool matchesRoomType = SelectedRoomType == "All Room Types"
            || string.Equals(room.RoomType, SelectedRoomType, StringComparison.OrdinalIgnoreCase);

        return matchesLevel && matchesStatus && matchesRoomType;
    }

    private void UpdateLevelOptions()
    {
        string previousLevel = SelectedLevel;

        LevelOptions.Clear();
        LevelOptions.Add("All Levels");

        foreach (string level in Rooms
                     .Select(room => room.Level)
                     .Where(level => !string.IsNullOrWhiteSpace(level))
                     .Distinct()
                     .OrderBy(level => level))
        {
            LevelOptions.Add(level);
        }

        SelectedLevel = LevelOptions.Contains(previousLevel)
            ? previousLevel
            : "All Levels";
    }

    private void UpdateRoomTypeSummary()
    {
        List<RoomFinishItem> visibleRooms = RoomsView.Cast<RoomFinishItem>().ToList();
        int chartTotal = Math.Max(visibleRooms.Count, 1);

        TotalRoomsCount = visibleRooms.Count;
        OkCount = visibleRooms.Count(room => GetChartStatus(room) == "OK");
        MissingDataCount = visibleRooms.Count(room => GetChartStatus(room) == "Missing Data");
        NeedsReviewCount = visibleRooms.Count(room => room.RoomType == "Needs Review");
        BathroomCount = visibleRooms.Count(room => room.RoomType == "Bathroom");
        KitchenCount = visibleRooms.Count(room => room.RoomType == "Kitchen");
        OfficeCount = visibleRooms.Count(room => room.RoomType == "Office");

        RoomTypeSummary.Clear();
        RoomTypeSummary.Add(CreateSummaryItem("Bathroom", BathroomCount, "#16A34A", chartTotal));
        RoomTypeSummary.Add(CreateSummaryItem("Kitchen", KitchenCount, "#2563EB", chartTotal));
        RoomTypeSummary.Add(CreateSummaryItem("Office", OfficeCount, "#7C3AED", chartTotal));
        RoomTypeSummary.Add(CreateSummaryItem("Needs Review", NeedsReviewCount, "#D97706", chartTotal));

        RoomTypeChartItems.Clear();
        foreach (IGrouping<string, RoomFinishItem> group in visibleRooms
                     .GroupBy(room => string.IsNullOrWhiteSpace(room.RoomType) ? "Unclassified" : room.RoomType)
                     .OrderBy(group => group.Key))
        {
            RoomTypeChartItems.Add(CreateSummaryItem(group.Key, group.Count(), GetRoomTypeColor(group.Key), chartTotal));
        }

        StatusChartItems.Clear();
        foreach (string statusName in new[] { "OK", "Missing Data", "Needs Review" })
        {
            int count = visibleRooms.Count(room => GetChartStatus(room) == statusName);
            StatusChartItems.Add(CreateSummaryItem(statusName, count, GetStatusColor(statusName), chartTotal));
        }
    }

    private static RoomTypeSummaryItem CreateSummaryItem(string name, int count, string color, int total)
    {
        return new RoomTypeSummaryItem
        {
            Name = name,
            Count = count,
            Color = color,
            Total = total
        };
    }

    private void Room_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not RoomFinishItem room || _isUpdatingRoomStatus)
        {
            return;
        }

        if (e.PropertyName is nameof(RoomFinishItem.FloorFinish)
            or nameof(RoomFinishItem.WallFinish)
            or nameof(RoomFinishItem.CeilingFinish)
            or nameof(RoomFinishItem.BaseFinish)
            or nameof(RoomFinishItem.CeilingHeight))
        {
            _isUpdatingRoomStatus = true;
            UpdateRoomStatus(room);
            _isUpdatingRoomStatus = false;
        }

        if (e.PropertyName is nameof(RoomFinishItem.RoomType)
            or nameof(RoomFinishItem.Status)
            or nameof(RoomFinishItem.FloorFinish)
            or nameof(RoomFinishItem.WallFinish)
            or nameof(RoomFinishItem.CeilingFinish)
            or nameof(RoomFinishItem.BaseFinish)
            or nameof(RoomFinishItem.CeilingHeight)
            or nameof(RoomFinishItem.IsCheckedForApply))
        {
            RoomsView.Refresh();
            UpdateRoomTypeSummary();
        }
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

    private static string GetStatusColor(string statusName)
    {
        return statusName switch
        {
            "OK" => "#16A34A",
            "Missing Data" => "#F97316",
            "Needs Review" => "#D97706",
            _ => "#9CA3AF"
        };
    }

    private static string GetRoomTypeColor(string roomType)
    {
        return roomType switch
        {
            "Bathroom" => "#0EA5A4",
            "Kitchen" => "#2563EB",
            "Office" => "#7C3AED",
            "Lobby" => "#64748B",
            "Storage" => "#6B7280",
            "Bedroom" => "#DB2777",
            "Corridor" => "#0F766E",
            "Meeting Room" => "#4F46E5",
            "Classroom" => "#0891B2",
            "Other" => "#78716C",
            "Needs Review" => "#D97706",
            _ => "#94A3B8"
        };
    }

    private List<RoomFinishItem> GetCheckedOrSelectedRooms(IEnumerable<RoomFinishItem> selectedRooms)
    {
        List<RoomFinishItem> checkedRooms = Rooms
            .Where(room => room.IsCheckedForApply)
            .ToList();

        if (checkedRooms.Count > 0)
        {
            return checkedRooms;
        }

        return selectedRooms.ToList();
    }

    private static void ApplyFinishRule(RoomFinishItem room, FinishRule finishRule)
    {
        if (!string.IsNullOrWhiteSpace(finishRule.RoomType))
        {
            room.RoomType = finishRule.RoomType;
        }

        room.FloorFinish = finishRule.FloorFinish;
        room.WallFinish = finishRule.WallFinish;
        room.CeilingFinish = finishRule.CeilingFinish;
        room.BaseFinish = finishRule.BaseFinish;
        room.CeilingHeight = finishRule.CeilingHeight;
        UpdateRoomStatus(room);
    }

    private static FinishRule CreateFallbackFinishRule(string instruction)
    {
        string lowerInstruction = instruction.ToLowerInvariant();

        if (ContainsAny(lowerInstruction, "bathroom", "bath", "toilet", "wc"))
        {
            return new FinishRule
            {
                RoomType = "Bathroom",
                FloorFinish = "Ceramic Tile",
                WallFinish = "Ceramic Tile",
                CeilingFinish = "Moisture Resistant Gypsum Board",
                BaseFinish = "Tile Skirting",
                CeilingHeight = "2.70",
                Reason = "water-resistant, easy to clean, and suitable for wet areas"
            };
        }

        if (ContainsAny(lowerInstruction, "kitchen", "pantry"))
        {
            return new FinishRule
            {
                RoomType = "Kitchen",
                FloorFinish = "Anti-slip Ceramic Tile",
                WallFinish = "Washable Paint",
                CeilingFinish = "Gypsum Board",
                BaseFinish = "Tile Skirting",
                CeilingHeight = "2.70",
                Reason = "durable, washable, and suitable for food preparation areas"
            };
        }

        if (lowerInstruction.Contains("office"))
        {
            return new FinishRule
            {
                RoomType = "Office",
                FloorFinish = "Vinyl Flooring",
                WallFinish = "Paint",
                CeilingFinish = "Acoustic Ceiling",
                BaseFinish = "Vinyl Skirting",
                CeilingHeight = "2.80",
                Reason = "comfortable, durable, and suitable for workspaces"
            };
        }

        if (ContainsAny(lowerInstruction, "lobby", "reception"))
        {
            return new FinishRule
            {
                RoomType = "Lobby",
                FloorFinish = "Marble",
                WallFinish = "Stone Cladding",
                CeilingFinish = "Gypsum Board",
                BaseFinish = "Marble Skirting",
                CeilingHeight = "3.20",
                Reason = "formal, durable, and suitable for public entrance areas"
            };
        }

        return new FinishRule
        {
            RoomType = "Needs Review",
            FloorFinish = "Vinyl Flooring",
            WallFinish = "Paint",
            CeilingFinish = "Gypsum Board",
            BaseFinish = "Vinyl Skirting",
            CeilingHeight = "2.70",
            Reason = "default general-purpose finish set"
        };
    }

    private static bool ContainsAny(string text, params string[] words)
    {
        return words.Any(text.Contains);
    }

    private void SetAiRecommendation(FinishRule finishRule)
    {
        _aiRecommendation = finishRule;
        AiPreviewRoomType = finishRule.RoomType;
        AiPreviewFloorFinish = finishRule.FloorFinish;
        AiPreviewWallFinish = finishRule.WallFinish;
        AiPreviewCeilingFinish = finishRule.CeilingFinish;
        AiPreviewBaseFinish = finishRule.BaseFinish;
        AiPreviewCeilingHeight = finishRule.CeilingHeight;
        AiPreviewReason = finishRule.Reason;
    }

    private static string BuildAiPreviewMessage(string prefix, FinishRule finishRule, List<RoomFinishItem> selectedRooms)
    {
        string selectionText = selectedRooms.Count == 0
            ? "No rooms are selected yet."
            : $"{selectedRooms.Count} rooms are selected: {string.Join(", ", selectedRooms.Select(RoomLabel))}.";
        string reasonText = string.IsNullOrWhiteSpace(finishRule.Reason)
            ? "Reason: suitable finish set for the instruction."
            : $"Reason: {finishRule.Reason}.";

        return $"{prefix}. Recommended Room Type: {finishRule.RoomType}. {selectionText} {reasonText} AI suggestions update the table only after you press Apply AI Suggestion.";
    }

    private static string BuildAppliedAiMessage(FinishRule finishRule, List<RoomFinishItem> rooms)
    {
        string roomWord = rooms.Count == 1 ? "room" : "rooms";
        string roomLabels = string.Join(", ", rooms.Select(RoomLabel));
        return $"AI suggestion applied to {rooms.Count} selected {roomWord}: {roomLabels}. Click Apply to Revit to write changes.";
    }

    private static void SetRoomTypeFromTemplate(RoomFinishItem room, string templateName)
    {
        string lowerName = templateName.ToLowerInvariant();

        if (lowerName.Contains("bathroom"))
        {
            room.RoomType = "Bathroom";
        }
        else if (lowerName.Contains("kitchen"))
        {
            room.RoomType = "Kitchen";
        }
        else if (lowerName.Contains("office"))
        {
            room.RoomType = "Office";
        }
        else if (lowerName.Contains("lobby"))
        {
            room.RoomType = "Lobby";
        }
        else if (lowerName.Contains("storage"))
        {
            room.RoomType = "Storage";
        }
    }

    private static void UpdateRoomStatus(RoomFinishItem room)
    {
        bool hasRequiredRoomData = !string.IsNullOrWhiteSpace(room.RoomNumber)
            && !string.IsNullOrWhiteSpace(room.RoomName)
            && room.Area > 0;

        room.Status = hasRequiredRoomData && RoomHasAnyFinishData(room)
            ? "OK"
            : "Missing Data";
    }

    private static bool RoomHasAnyFinishData(RoomFinishItem room)
    {
        return !string.IsNullOrWhiteSpace(room.FloorFinish)
            || !string.IsNullOrWhiteSpace(room.WallFinish)
            || !string.IsNullOrWhiteSpace(room.CeilingFinish)
            || !string.IsNullOrWhiteSpace(room.BaseFinish)
            || !string.IsNullOrWhiteSpace(room.CeilingHeight);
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
        return !string.IsNullOrWhiteSpace(room.RoomNumber)
            ? $"Room {room.RoomNumber}"
            : $"Room {room.RoomName}";
    }

}
