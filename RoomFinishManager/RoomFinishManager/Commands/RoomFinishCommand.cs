using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RoomFinishManager.Views;

namespace RoomFinishManager.Commands;

[Transaction(TransactionMode.Manual)]
public class RoomFinishCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        Document document = commandData.Application.ActiveUIDocument.Document;
        var window = new RoomFinishWindow(document);
        window.ShowDialog();

        return Result.Succeeded;
    }
}
