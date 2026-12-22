using System;
using System.Threading.Tasks;
using KittyRef.Desktop.Models;
using KittyRef.Desktop.Room.Interfaces;

namespace KittyRef.Desktop.ViewModels.Components.Modals
{
    public class CreatePlaylistItemModalViewModel : PlaylistItemModalViewModel
    {
        public override string Title => "Create Playlist Item";

        public CreatePlaylistItemModalViewModel(IPlaylistLookupController playlistLookupController,
            Func<PlaylistItemSetting, Task<bool>> method) : base(playlistLookupController, null, method)
        {
        }
    }
}
