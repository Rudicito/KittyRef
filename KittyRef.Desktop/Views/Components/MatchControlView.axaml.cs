using Avalonia.Controls;
using KittyRef.Desktop.Interfaces;
using KittyRef.Desktop.ViewModels.Components;

namespace KittyRef.Desktop.Views.Components
{
    public partial class MatchControlView : UserControl
    {
        public MatchControlView()
        {
            if (Design.IsDesignMode)
                Design.SetDataContext(this, new MatchControlViewModel(new FakeMatchController()));
            InitializeComponent();
        }
    }
}

