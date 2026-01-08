
using Autodesk.Revit.UI;

using System.Reflection;

namespace AssignmentX1
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication app)
        {
            RibbonPanel panel = app.CreateRibbonPanel("AssignmentX1", "Panel");

            PushButtonData btn = new PushButtonData(
                "MyCommandBtn",
                "My Command",
                Assembly.GetExecutingAssembly().Location,
                "AssignmentX1.Commands.MyCommand"
            );

            panel.AddItem(btn);
            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication app)
        {
            return Result.Succeeded;
        }
    }
}