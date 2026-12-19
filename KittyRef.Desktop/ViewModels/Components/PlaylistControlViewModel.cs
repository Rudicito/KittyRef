using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using KittyRef.Core.Models;
using KittyRef.Desktop.Interfaces;
using KittyRef.Desktop.Room.Interfaces;

namespace KittyRef.Desktop.ViewModels.Components
{
    public partial class PlaylistControlViewModel : ViewModelBase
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
            await modalHost.ShowModal();
        }

        [RelayCommand]
        private async Task deletePlaylistItemSettings(PlaylistItem item)
        {
        }
    }
}
