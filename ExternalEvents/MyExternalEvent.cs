
using AssignmentX1.WPF.Models;

using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using System;
using System.Collections.Generic;
using System.Linq;

namespace AssignmentX1.ExternalEvents
{
    public class MyExternalEventHandler : IExternalEventHandler
    {
        public List<MyModel> SelectedLevels { get; set; } = new List<MyModel>();
        public int SelectedRadio { get; set; } = 0; // 0 = Floor, 1 = Ceiling

        public event Action OnError;
        public event Action OnSuccess;

        public void Execute(UIApplication app)
        {
            try
            {
                var uiDoc = app.ActiveUIDocument;
                var doc = uiDoc?.Document;
                if (doc == null)
                    throw new InvalidOperationException("No active document.");

                if (SelectedLevels == null || SelectedLevels.Count == 0)
                    throw new InvalidOperationException("No levels selected.");

                var floorPlanType = new FilteredElementCollector(doc)
                    .OfClass(typeof(ViewFamilyType))
                    .Cast<ViewFamilyType>()
                    .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.FloorPlan);

                var ceilingPlanType = new FilteredElementCollector(doc)
                    .OfClass(typeof(ViewFamilyType))
                    .Cast<ViewFamilyType>()
                    .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.CeilingPlan);

                if (SelectedRadio == 0 && floorPlanType == null)
                    throw new InvalidOperationException("No Floor Plan type found in this document.");
                if (SelectedRadio != 0 && ceilingPlanType == null)
                    throw new InvalidOperationException("No Ceiling Plan type found in this document.");

                using (var tx = new Transaction(doc, "Create Floor & Ceiling Plan"))
                {
                    tx.Start();

                    foreach (var level in SelectedLevels)
                    {
                        if (level?.Id == null) continue;

                        var vftId = (SelectedRadio == 0 ? floorPlanType.Id : ceilingPlanType.Id);
                        var vt = (SelectedRadio == 0 ? ViewType.FloorPlan : ViewType.CeilingPlan);

                        // Avoid duplicates for that level/type
                        //bool exists = new FilteredElementCollector(doc)
                        //    .OfClass(typeof(ViewPlan))
                        //    .Cast<ViewPlan>()
                        //    .Any(vp => vp.ViewType == vt && vp.GenLevel?.Id == level.Id);

                        //if (!exists)
                            ViewPlan.Create(doc, vftId, level.Id);
                    }

                    tx.Commit();
                }

                OnSuccess?.Invoke();
            }
            catch (Exception ex)
            {
                OnError?.Invoke();
                TaskDialog.Show("Create Views", $"Failed: {ex.Message}");
            }
        }

        public string GetName() => "MyExternalEvent";
    }
}
