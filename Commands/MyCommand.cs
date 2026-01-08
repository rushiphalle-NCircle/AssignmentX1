
using AssignmentX1.WPF.Models;
using AssignmentX1.WPF.Views;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.Attributes;
using System.Linq;

namespace AssignmentX1.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class MyCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var uiDoc = commandData.Application.ActiveUIDocument;
            var doc = uiDoc?.Document;

            if (doc == null)
            {
                message = "No active document.";
                return Result.Failed;
            }

            var levels = new FilteredElementCollector(doc)
                         .OfCategory(BuiltInCategory.OST_Levels)
                         .WhereElementIsNotElementType()
                         .Cast<Level>()
                         .Select(l => new MyModel { Id = l.Id, Name = l.Name, IsSelected = false })
                         .OrderBy(m => m.Name)
                         .ToList();

            var window = new MyView(levels);
            window.ShowDialog();

            return Result.Succeeded;
        }
    }
}