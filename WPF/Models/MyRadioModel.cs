using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentX1.WPF.Models
{
    public class MyRadioModel
    {
        public enum Plans{
            FLOORPLAN,
            CEILINGPLAN
        }
        private Plans _selectedPlan;
        public Plans SelectedItem
        {
            get => _selectedPlan;
            set
            {
                _selectedPlan = value;
            }
        }
    }
}
