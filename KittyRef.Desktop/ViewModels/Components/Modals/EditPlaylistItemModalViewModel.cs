
using System;
using System.Threading.Tasks;
using KittyRef.Desktop.Models;
using KittyRef.Desktop.Room.Interfaces;

namespace KittyRef.Desktop.ViewModels.Components.Modals
{
    public class EditPlaylistItemModalViewModel : PlaylistItemModalViewModel
    {
        public override string Title => "Edit Playlist Item";

        public EditPlaylistItemModalViewModel(IPlaylistLookupController playlistLookupController,
            PlaylistItemSetting playlistItemSetting, Func<PlaylistItemSetting, Task<bool>> method)
            : base(playlistLookupController, playlistItemSetting, method)
        {
        }
    }
}
