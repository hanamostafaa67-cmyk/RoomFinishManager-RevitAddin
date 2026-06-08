using System.Linq;
using System.Reflection;
using Autodesk.Revit.UI;

namespace RoomFinishManager;

public class App : IExternalApplication
{
    private const string TabName = "NGU Tools";
    private const string PanelName = "Room Tools";
    private const string ButtonName = "RoomFinishManagerButton";

    public Result OnStartup(UIControlledApplication application)
    {
        try
        {
            CreateRibbonTabIfNeeded(application);

            RibbonPanel panel = GetOrCreateRibbonPanel(application);
            AddRoomFinishButtonIfNeeded(panel);

            return Result.Succeeded;
        }
        catch
        {
            return Result.Failed;
        }
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        return Result.Succeeded;
    }

    private static void CreateRibbonTabIfNeeded(UIControlledApplication application)
    {
        try
        {
            application.CreateRibbonTab(TabName);
        }
        catch (Autodesk.Revit.Exceptions.ArgumentException)
        {
            // Revit throws this when the tab already exists.
        }
    }

    private static RibbonPanel GetOrCreateRibbonPanel(UIControlledApplication application)
    {
        RibbonPanel? existingPanel = application
            .GetRibbonPanels(TabName)
            .FirstOrDefault(panel => panel.Name == PanelName);

        return existingPanel ?? application.CreateRibbonPanel(TabName, PanelName);
    }

    private static void AddRoomFinishButtonIfNeeded(RibbonPanel panel)
    {
        bool buttonAlreadyExists = panel
            .GetItems()
            .Any(item => item.Name == ButtonName);

        if (buttonAlreadyExists)
        {
            return;
        }

        string assemblyPath = Assembly.GetExecutingAssembly().Location;

        var buttonData = new PushButtonData(
            ButtonName,
            "RoomFinish\nManager",
            assemblyPath,
            "RoomFinishManager.Commands.RoomFinishCommand")
        {
            ToolTip = "Scan rooms, edit finishes, apply templates, use AI suggestions, export reports, and write finish data back to Revit.",
            LongDescription = "RoomFinish Manager automates room finish schedule preparation by scanning placed rooms, applying finish templates, using AI recommendations, and writing finish parameters back to Revit safely through transactions."
        };

        panel.AddItem(buttonData);
    }
}
