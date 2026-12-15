using KittyRef.Desktop.Models;
using KittyRef.Desktop.ViewModels.Modals;

namespace KittyRef.Desktop.ViewModels.Components.Modals
{
    public class PlaylistItemModalViewModel : ModalViewModel<PlaylistItemChanges>
    {
        public override string Title => "Edit playlist Item";
    }
}
