
using KittyRef.Desktop.Models;

namespace KittyRef.Desktop.ViewModels.Components.Modals
{
    public class EditPlaylistItemModalViewModel : PlaylistItemModalViewModel
    {
        public override string Title => "Edit Playlist Item";

        public EditPlaylistItemModalViewModel(PlaylistItemSetting playlistItemSetting) : base(playlistItemSetting)
        {
        }
    }
}
