using System.Collections.Generic;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Mods;

namespace KittyRef.Desktop.Models
{
    public class PlaylistItemSetting
    {
        public Ruleset? Ruleset = null;
        public int BeatmapId = -1;
        public IEnumerable<Mod> RequiredMods = [];
        public IEnumerable<Mod> AllowedMods = [];
        public bool Freestyle = false;
    }
}
