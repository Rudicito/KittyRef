using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Api.Models;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Mods;
using KittyRef.Desktop.Room.Interfaces;

namespace KittyRef.Desktop.Room.Dummies
{
    public class DummyPlaylistController : ObservableObject, IPlaylistController
    {
        public ObservableCollection<PlaylistItem> Playlist { get; } = [new PlaylistItem()];

        public Task<bool> EditCurrentPlaylistItem(long playlistItemId, Ruleset? ruleset, int? beatmapId = null,
            IEnumerable<Mod>? requiredMods = null, IEnumerable<Mod>? allowedMods = null, bool? freestyle = null)
        {
            throw new System.NotImplementedException();
        }

        public Task<bool> AddPlaylistItem(Ruleset ruleset, int beatmapId, IEnumerable<Mod>? requiredMods = null, IEnumerable<Mod>? allowedMods = null,
            bool freestyle = false)
        {
            throw new System.NotImplementedException();
        }

        public Task<bool> EditPlaylistItem(long playlistItemId, Ruleset? ruleset, int? beatmapId = null, IEnumerable<Mod>? requiredMods = null,
            IEnumerable<Mod>? allowedMods = null, bool? freestyle = null)
            => Task.FromResult(true);

        public Task<bool> RemovePlaylistItem(long playlistItemId)
            => Task.FromResult(true);

        public Task<BeatmapDto> Lookup(int beatmapId)
            => Task.FromResult(new BeatmapDto
            {
                Id = 75,
                OriginalRuleset = Ruleset.Osu,
                Title = "DISCO PRINCE",
                Url = "https://osu.ppy.sh/beatmapsets/1#osu/75"
            });

    }
}
