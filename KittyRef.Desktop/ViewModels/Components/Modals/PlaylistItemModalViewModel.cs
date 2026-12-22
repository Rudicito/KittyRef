using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KittyRef.Core.Models;
using KittyRef.Desktop.Models;
using KittyRef.Desktop.ViewModels.Components.Mods;
using KittyRef.Desktop.ViewModels.Modals;

namespace KittyRef.Desktop.ViewModels.Components.Modals
{
    public abstract partial class PlaylistItemModalViewModel : ValidatorModalViewModel
    {
        public Func<PlaylistItemSetting, Task<bool>> Method { get; }
        public Ruleset[] ConvertTargets { get; } = [Ruleset.Taiko, Ruleset.Catch, Ruleset.Mania];

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required]
        [RegularExpression(@"^\d*$", ErrorMessage = "Invalid beatmap ID")]
        public partial string BeatmapId { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConvert))]
        public partial Ruleset? MapRuleset { get; set; }

        [ObservableProperty]
        public partial bool ConvertEnabled { get; set; } = false;

        [ObservableProperty]
        public partial Ruleset? ConvertRuleset { get; set; }

        public bool CanConvert => MapRuleset == Ruleset.Osu;

        private Ruleset? playedRuleset => ConvertRuleset ?? MapRuleset;

        [ObservableProperty]
        public partial bool FreestyleEnabled { get; set; } = false;

        [ObservableProperty]
        public partial bool FreeModsEnabled { get; set; } = false;

        partial void OnConvertEnabledChanged(bool value)
        {
            ConvertRuleset = value ? ConvertTargets[0] : null;
        }

        partial void OnMapRulesetChanged(Ruleset? value)
        {
            if (value == null) return;

            RequiredModsSelection.Update(value.Value, FreestyleEnabled);
            FreeModsSelection.Update(value.Value);
        }

        partial void OnFreestyleEnabledChanged(bool value)
        {
            if (playedRuleset != null)
                RequiredModsSelection.Update(playedRuleset.Value, value);
        }

        public RequiredModsSelection RequiredModsSelection { get; private set; }
        public FreeModsSelection FreeModsSelection { get; private set; }

        public PlaylistItemModalViewModel(PlaylistItemSetting? playlistItemSetting,
            Func<PlaylistItemSetting, Task<bool>> method)
        {
            Method = method;
            playlistItemSetting ??= new PlaylistItemSetting();

            RequiredModsSelection = new RequiredModsSelection();
            FreeModsSelection = new FreeModsSelection(RequiredModsSelection);
            if (playlistItemSetting.Ruleset != null)
            {
                RequiredModsSelection.Update(playlistItemSetting.Ruleset.Value, playlistItemSetting.Freestyle);
                FreeModsSelection.Update(playlistItemSetting.Ruleset.Value);
            }

            BeatmapId = playlistItemSetting.BeatmapId == -1 ? "" : playlistItemSetting.BeatmapId.ToString();
            MapRuleset = playlistItemSetting.Ruleset;
            FreestyleEnabled = playlistItemSetting.Freestyle;

            RequiredModsSelection.SetMods(playlistItemSetting.RequiredMods);
            FreeModsSelection.SetMods(playlistItemSetting.AllowedMods);
        }

        protected override bool Validate()
        {
            if (!base.Validate())
                return false;

            return !RequiredModsSelection.HasErrors && !FreeModsSelection.HasErrors;
        }

        [RelayCommand]
        public async Task Confirm()
        {
            if (!Validate())
                return;

            // We don't want that
            if (playedRuleset == null)
                return;

            var playlistItem = new PlaylistItemSetting
            {
                Ruleset = playedRuleset,
                BeatmapId = int.Parse(BeatmapId),
                RequiredMods = RequiredModsSelection.SelectedMods,
                AllowedMods = FreeModsSelection.SelectedMods,
                Freestyle = FreeModsEnabled
            };

            bool success = await Method.Invoke(playlistItem);
            if (success)
                Close();
        }
    }
}
