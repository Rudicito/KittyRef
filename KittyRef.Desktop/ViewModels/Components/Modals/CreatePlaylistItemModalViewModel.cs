using System;
using System.Threading.Tasks;
using KittyRef.Desktop.Models;

namespace KittyRef.Desktop.ViewModels.Components.Modals
{
    public class CreatePlaylistItemModalViewModel : PlaylistItemModalViewModel
    {
        public override string Title => "Create Playlist Item";

        public CreatePlaylistItemModalViewModel(Func<PlaylistItemSetting, Task<bool>> method) : base(null, method)
        {
        }
    }
}
