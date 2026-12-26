using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KittyRef.Core.Models;
using KittyRef.Desktop.Interfaces;
using KittyRef.Desktop.Models;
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
        private async Task editPlaylistItemSettings(PlaylistItem item)
        {
            await modalHost.ShowModal(new EditPlaylistItemModalViewModel(playlistController, item.FromModel(), async s
                => await playlistController.EditPlaylistItem(item.PlaylistItemId, s.Ruleset, s.BeatmapId, s.RequiredMods, s.AllowedMods, s.Freestyle))
            );
        }

        [RelayCommand]
        private async Task createPlaylistItemSettings(PlaylistItem item)
        {
            await modalHost.ShowModal(new CreatePlaylistItemModalViewModel(playlistController, async s
                => await playlistController.AddPlaylistItem(s.Ruleset, s.BeatmapId, s.RequiredMods, s.AllowedMods, s.Freestyle))
            );
        }

        [RelayCommand]
        private async Task deletePlaylistItemSettings(PlaylistItem item)
        {
            await playlistController.RemovePlaylistItem(item.PlaylistItemId);
        }
    }
}
