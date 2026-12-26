using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Mods;
using KittyRef.Core.Referee;

namespace KittyRef.Desktop.Room.Interfaces
{
    public interface IPlaylistController : IPlaylistLookupController, INotifyPropertyChanged
    {
        ObservableCollection<PlaylistItem> Playlist { get; }

        /// <inheritdoc cref="IRefereeHubServer.EditCurrentPlaylistItem"/>
        Task<bool> EditCurrentPlaylistItem(long playlistItemId,
            Ruleset? ruleset,
            int? beatmapId = null,
            IEnumerable<Mod>? requiredMods = null,
            IEnumerable<Mod>? allowedMods = null,
            bool? freestyle = null
        );

        /// <inheritdoc cref="IRefereeHubServer.AddPlaylistItem"/>
        Task<bool> AddPlaylistItem(Ruleset ruleset,
            int beatmapId,
            IEnumerable<Mod>? requiredMods = null,
            IEnumerable<Mod>? allowedMods = null,
            bool freestyle = false
        );

        /// <inheritdoc cref="IRefereeHubServer.EditPlaylistItem"/>
        Task<bool> EditPlaylistItem(long playlistItemId,
            Ruleset? ruleset,
            int? beatmapId = null,
            IEnumerable<Mod>? requiredMods = null,
            IEnumerable<Mod>? allowedMods = null,
            bool? freestyle = null
        );

        /// <inheritdoc cref="IRefereeHubServer.RemovePlaylistItem"/>
        Task<bool> RemovePlaylistItem(long playlistItemId);
    }
}
