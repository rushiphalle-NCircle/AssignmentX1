
using AssignmentX1.ExternalEvents;
using AssignmentX1.WPF.Models;
using AssignmentX1.RelayCommands;

using Autodesk.Revit.UI;

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace AssignmentX1.WPF.ViewModels
{
    public class MyViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly ExternalEvent _myEvent;
        private readonly MyExternalEventHandler _myEventHandler;

        public ObservableCollection<MyModel> Levels { get; }

        // Expose a property that matches your XAML binding name: SelectedPlan
        private MyRadioModel.Plans _selectedPlan = MyRadioModel.Plans.FLOORPLAN;
        public MyRadioModel.Plans SelectedPlan
        {
            get => _selectedPlan;
            set
            {
                if (_selectedPlan == value) return;
                _selectedPlan = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedPlan)));
                // Requery commands if needed
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand CreateViewCommand { get; }

        private readonly Action _onSuccess;
        private readonly Action _onErr;

        public MyViewModel(
            System.Collections.Generic.IEnumerable<MyModel> levels,
            ExternalEvent myEvent,
            MyExternalEventHandler myEventHandler,
            Action onSuccess,
            Action onErr)
        {
            Levels = new ObservableCollection<MyModel>(levels ?? Enumerable.Empty<MyModel>());
            _myEvent = myEvent ?? throw new ArgumentNullException(nameof(myEvent));
            _myEventHandler = myEventHandler ?? throw new ArgumentNullException(nameof(myEventHandler));
            _onSuccess = onSuccess;
            _onErr = onErr;

            // Robust RelayCommand (see section 4), with CanExecute that depends on selection
            CreateViewCommand = new RelayCommand(CreateView, CanCreateView);

            // If you want button enablement to update when items change selection:
            foreach (var item in Levels)
            {
                item.PropertyChanged += (_, __) => System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }

        private bool CanCreateView()
        {
            // Enable only when at least one level is selected
            return Levels.Any(l => l.IsSelected);
        }

        public void CreateView()
        {
            var selectedLevels = Levels.Where(level => level.IsSelected).ToList();

            if (selectedLevels.Count == 0)
            {
                _onErr?.Invoke();
                return;
            }

            // Map selected plan
            int selectedRadio = (int)SelectedPlan;

            // Align with the handler's property names (see section 2)
            _myEventHandler.SelectedLevels = selectedLevels;
            _myEventHandler.SelectedRadio = selectedRadio;

            // Assign (not +=) to avoid accumulating multiple subscriptions
            _myEventHandler.OnError += _onErr;
            _myEventHandler.OnSuccess += _onSuccess;

            _myEvent.Raise();
        }
    }
}

