using System.Collections.Generic;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Mods;

namespace KittyRef.Desktop.Models
{
    public class PlaylistItemSetting
    {
        public Ruleset Ruleset;
        public Ruleset OriginalRuleset;
        public int BeatmapId = -1;
        public IEnumerable<Mod> RequiredMods = [];
        public IEnumerable<Mod> AllowedMods = [];
        public bool Freestyle;
    }

    public static class PlaylistItemSettingExtensions
    {
        public static PlaylistItemSetting FromModel(this PlaylistItem pi)
        {
            //todo: maybe need to Clone()???
            // don't think so...
            return new PlaylistItemSetting
            {
                Ruleset = pi.Ruleset,
                OriginalRuleset = pi.OriginalRuleset,
                BeatmapId = pi.BeatmapId,
                RequiredMods = pi.RequiredMods,
                AllowedMods = pi.AllowedMods,
                Freestyle = pi.Freestyle
            };
        }
    }
}
