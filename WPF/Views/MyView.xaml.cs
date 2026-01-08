
using AssignmentX1.ExternalEvents;
using AssignmentX1.WPF.Models;
using AssignmentX1.WPF.ViewModels;

using Autodesk.Revit.UI;

using System.Collections.Generic;
using System.Windows;

namespace AssignmentX1.WPF.Views
{
    public partial class MyView : Window
    {
        public MyView(List<MyModel> levels)
        {
            InitializeComponent();

            var handler = new MyExternalEventHandler();
            var myEvent = ExternalEvent.Create(handler);

            // Optional: define actions for feedback
            void OnSuccess()
            {
                MessageBox.Show(this, "Views created successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                // Close after success if you want:
                // this.Close();
            }

            void OnError()
            {
                MessageBox.Show(this, "Please select at least one level or fix errors.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            DataContext = new MyViewModel(levels, myEvent, handler, OnSuccess, OnError);
        }
    }
}
