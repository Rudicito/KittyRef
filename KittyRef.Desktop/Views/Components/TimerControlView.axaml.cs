using Avalonia.Controls;
using KittyRef.Desktop.Interfaces;
using KittyRef.Desktop.ViewModels.Components;

namespace KittyRef.Desktop.Views.Components
{
    public partial class TimerControlView : UserControl
    {
        public TimerControlView()
        {
            if (Design.IsDesignMode)
               Design.SetDataContext(this, new TimerControlViewModel(new FakeTimerController()));
            InitializeComponent();
        }
    }
}

