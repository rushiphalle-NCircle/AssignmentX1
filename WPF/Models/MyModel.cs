
using Autodesk.Revit.DB;

using System.ComponentModel;

namespace AssignmentX1.WPF.Models
{
    public class MyModel : INotifyPropertyChanged
    {
        public ElementId Id { get; set; }
        public string Name { get; set; }

        private bool _isSelected;
        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                _isSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }
    }
}
