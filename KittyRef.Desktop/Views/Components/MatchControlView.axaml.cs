using Avalonia.Controls;
using KittyRef.Desktop.Interfaces;
using KittyRef.Desktop.ViewModels.Components;

namespace KittyRef.Desktop.Views.Components
{
    public partial class StartMatch : UserControl
    {
        public StartMatch()
        {
            if (Design.IsDesignMode)
            {
                Design.SetDataContext(this, new MatchControlViewModel(new FakeMatchController()));
            }
            InitializeComponent();
        }
    }
}

