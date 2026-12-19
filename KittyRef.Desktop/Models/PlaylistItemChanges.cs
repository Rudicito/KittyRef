using System.Collections.Generic;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Mods;

namespace KittyRef.Desktop.Models
{
    public class PlaylistItemChanges
    {
        public Ruleset Ruleset;
        public int BeatmapId;
        public IEnumerable<Mod> RequiredMods = [];
        public IEnumerable<Mod> AllowedMods = [];
        public bool Freestyle;
    }
}
