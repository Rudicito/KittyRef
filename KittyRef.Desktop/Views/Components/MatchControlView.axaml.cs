using Avalonia.Controls;
using KittyRef.Desktop.Room.Dummies;
using KittyRef.Desktop.ViewModels.Components;

namespace KittyRef.Desktop.Views.Components
{
    public partial class MatchControlView : UserControl
    {
        public MatchControlView()
        {
            if (Design.IsDesignMode)
                Design.SetDataContext(this, new MatchControlViewModel(new DummyMatchController()));
            InitializeComponent();
        }
    }
}

