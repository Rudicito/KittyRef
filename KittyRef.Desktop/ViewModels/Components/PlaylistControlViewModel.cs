using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KittyRef.Core.Models;
using KittyRef.Desktop.Interfaces;
using KittyRef.Desktop.Room.Interfaces;
using KittyRef.Desktop.ViewModels.Components.Modals;

namespace KittyRef.Desktop.ViewModels.Components
{
    public partial class PlaylistControlViewModel : ObservableObject
    {
        private readonly IModalHost modalHost;
        private readonly IPlaylistController playlistController;

        public PlaylistControlViewModel(IModalHost modalHost, IPlaylistController playlistController)
        {
            this.modalHost = modalHost;
            this.playlistController = playlistController;
        }

        public ObservableCollection<PlaylistItem> Playlist => playlistController.Playlist;

        [RelayCommand]
        private async Task openPlaylistItemSettings(PlaylistItem item)
        {
            await modalHost.ShowModal(new EditPlaylistItemModalViewModel());
        }

        [RelayCommand]
        private async Task createPlaylistItemSettings(PlaylistItem item)
        {
            await modalHost.ShowModal(new CreatePlaylistItemModalViewModel());
        }

        [RelayCommand]
        private async Task deletePlaylistItemSettings(PlaylistItem item)
        {
            //todo
        }
    }
}
