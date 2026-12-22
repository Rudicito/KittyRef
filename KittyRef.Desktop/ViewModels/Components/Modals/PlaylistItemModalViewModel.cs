using System.ComponentModel.DataAnnotations;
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
        public Ruleset[] ConvertTargets { get; } = [Ruleset.Taiko, Ruleset.Catch, Ruleset.Mania];

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required]
        [RegularExpression(@"^\d*$", ErrorMessage = "Invalid beatmap ID")]
        public partial string BeatmapId { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConvert))]
        public partial Ruleset Ruleset { get; set; }

        [ObservableProperty]
        public partial bool ConvertEnabled { get; set; } = false;

        [ObservableProperty]
        public partial Ruleset? ConvertRuleset { get; set; }

        public bool CanConvert => Ruleset == Ruleset.Osu;

        private Ruleset playedRuleset => ConvertRuleset ?? Ruleset;

        [ObservableProperty]
        public partial bool FreestyleEnabled { get; set; } = false;

        [ObservableProperty]
        public partial bool FreeModsEnabled { get; set; } = false;

        partial void OnConvertEnabledChanged(bool value)
        {
            ConvertRuleset = value ? ConvertTargets[0] : null;
        }

        partial void OnRulesetChanged(Ruleset value)
        {
            RequiredModsSelection.Update(value, FreestyleEnabled);
            FreeModsSelection.Update(value);
        }

        partial void OnFreestyleEnabledChanged(bool value)
        {
            RequiredModsSelection.Update(playedRuleset, value);
        }

        private void updateMods()
        {
            RequiredModsSelection.Update(playedRuleset, FreestyleEnabled);
            FreeModsSelection.Update(playedRuleset);
        }

        public RequiredModsSelection RequiredModsSelection { get; private set; }
        public FreeModsSelection FreeModsSelection { get; private set; }

        public PlaylistItemModalViewModel(PlaylistItemSetting? playlistItemSetting)
        {
            playlistItemSetting ??= new PlaylistItemSetting();

            RequiredModsSelection = new RequiredModsSelection();
            FreeModsSelection = new FreeModsSelection(RequiredModsSelection);
            if (playlistItemSetting.Ruleset != null)
            {
                RequiredModsSelection.Update(playlistItemSetting.Ruleset.Value, playlistItemSetting.Freestyle);
                FreeModsSelection.Update(playlistItemSetting.Ruleset.Value);
            }

            BeatmapId = playlistItemSetting.BeatmapId == -1 ? "" : playlistItemSetting.BeatmapId.ToString();
            playedRuleset = playlistItemSetting.Ruleset;
            FreestyleEnabled = playlistItemSetting.Freestyle;
        }

        protected override bool Validate()
        {
            if (!base.Validate())
                return false;

            return !RequiredModsSelection.HasErrors && !FreeModsSelection.HasErrors;
        }

        [RelayCommand]
        public void Confirm()
        {
            if (!Validate())
                return;

            Complete(new PlaylistItemSetting
            {
                Ruleset = playedRuleset,
                BeatmapId = int.Parse(BeatmapId),
                RequiredMods = RequiredModsSelection.SelectedMods,
                AllowedMods = FreeModsSelection.SelectedMods,
                Freestyle = FreeModsEnabled
            });
        }
    }
}
