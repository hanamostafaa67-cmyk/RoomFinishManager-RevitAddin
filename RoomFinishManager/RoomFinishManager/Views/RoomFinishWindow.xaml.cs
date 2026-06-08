using System.Diagnostics;
using System.Windows;
using Autodesk.Revit.DB;
using Microsoft.Win32;
using RoomFinishManager.Models;
using RoomFinishManager.ViewModels;

namespace RoomFinishManager.Views;

public partial class RoomFinishWindow : Window
{
    public RoomFinishWindow(Document document)
    {
        InitializeComponent();
        DataContext = new RoomFinishViewModel(document);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ApplyTemplateButton_Click(object sender, RoutedEventArgs e)
    {
        CommitGridEdits();

        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        List<RoomFinishItem> selectedRooms = RoomsDataGrid.SelectedItems
            .OfType<RoomFinishItem>()
            .ToList();

        viewModel.ApplyTemplateToRooms(selectedRooms);
    }

    private async void GenerateAiSuggestionButton_Click(object sender, RoutedEventArgs e)
    {
        CommitGridEdits();

        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        List<RoomFinishItem> selectedRooms = RoomsDataGrid.SelectedItems
            .OfType<RoomFinishItem>()
            .ToList();

        await viewModel.GenerateAiSuggestionAsync(selectedRooms);
    }

    private void ApplyAiSuggestionButton_Click(object sender, RoutedEventArgs e)
    {
        CommitGridEdits();

        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        List<RoomFinishItem> selectedRooms = RoomsDataGrid.SelectedItems
            .OfType<RoomFinishItem>()
            .ToList();

        viewModel.ApplyAiSuggestionToRooms(selectedRooms);
    }

    private void SaveAiSuggestionButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        viewModel.SaveAiSuggestionAsTemplate();
    }

    private void ClearAiSuggestionButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        viewModel.ClearAiSuggestion();
    }

    private void ExplainMissingDataButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        viewModel.ExplainMissingData();
    }

    private void GenerateSummaryReportButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        viewModel.GenerateSummaryReport();
    }

    private void ExportCsvButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Export Visible Rooms CSV",
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"RoomFinishSchedule_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            if (viewModel.ExportVisibleRoomsToCsv(dialog.FileName))
            {
                AskToOpenExportedFile(dialog.FileName);
            }
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Export failed: {exception.Message}",
                "RoomFinish Manager Export",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void ExportSummaryButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Export Summary Report",
            Filter = "Text files (*.txt)|*.txt",
            FileName = $"RoomFinishSummary_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            if (viewModel.ExportSummaryReport(dialog.FileName))
            {
                AskToOpenExportedFile(dialog.FileName);
            }
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Export failed: {exception.Message}",
                "RoomFinish Manager Export",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void SaveTemplateButton_Click(object sender, RoutedEventArgs e)
    {
        CommitGridEdits();

        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        List<RoomFinishItem> selectedRooms = RoomsDataGrid.SelectedItems
            .OfType<RoomFinishItem>()
            .ToList();

        viewModel.SaveCustomTemplateFromRooms(selectedRooms);
    }

    private void MarkBathroomButton_Click(object sender, RoutedEventArgs e)
    {
        MarkRoomType("Bathroom");
    }

    private void MarkKitchenButton_Click(object sender, RoutedEventArgs e)
    {
        MarkRoomType("Kitchen");
    }

    private void MarkOfficeButton_Click(object sender, RoutedEventArgs e)
    {
        MarkRoomType("Office");
    }

    private void ReloadTemplatesButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        viewModel.ReloadCustomTemplates();
    }

    private void HelpButton_Click(object sender, RoutedEventArgs e)
    {
        string helpText =
            "Step 1: Scan Rooms\n" +
            "Step 2: Select rooms\n" +
            "Step 3: Choose a finish template or use AI Smart Fill\n" +
            "Step 4: Review the table\n" +
            "Step 5: Click Apply to Revit\n\n" +
            "Note: AI fills the table only; it does not directly modify Revit.";

        MessageBox.Show(helpText, "RoomFinish Manager Help", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void RoomsDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        List<RoomFinishItem> selectedRooms = RoomsDataGrid.SelectedItems
            .OfType<RoomFinishItem>()
            .ToList();

        viewModel.UpdateSelectedRoomsCount(selectedRooms);
    }

    private void CommitGridEdits()
    {
        RoomsDataGrid.CommitEdit();
        RoomsDataGrid.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Row, true);
    }

    private void MarkRoomType(string roomType)
    {
        CommitGridEdits();

        if (DataContext is not RoomFinishViewModel viewModel)
        {
            return;
        }

        List<RoomFinishItem> selectedRooms = RoomsDataGrid.SelectedItems
            .OfType<RoomFinishItem>()
            .ToList();

        viewModel.MarkRoomTypeForRooms(selectedRooms, roomType);
    }

    private void AskToOpenExportedFile(string filePath)
    {
        MessageBoxResult result = MessageBox.Show(
            "Export completed. Do you want to open the file now?",
            "RoomFinish Manager Export",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"The file was exported, but Windows could not open it: {exception.Message}",
                "RoomFinish Manager Export",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}
