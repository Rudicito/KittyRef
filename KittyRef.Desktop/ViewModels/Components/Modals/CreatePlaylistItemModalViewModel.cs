using KittyRef.Desktop.Models;

namespace KittyRef.Desktop.ViewModels.Components.Modals
{
    public class CreatePlaylistItemModalViewModel : PlaylistItemModalViewModel
    {
        public override string Title => "Create Playlist Item";

        public CreatePlaylistItemModalViewModel() : base(null)
        {
        }
    }
}
