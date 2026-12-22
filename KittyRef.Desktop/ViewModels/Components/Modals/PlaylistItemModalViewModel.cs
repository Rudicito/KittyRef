using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KittyRef.Core.Models;
using KittyRef.Desktop.Models;
using KittyRef.Desktop.Room.Interfaces;
using KittyRef.Desktop.ViewModels.Components.Mods;
using KittyRef.Desktop.ViewModels.Modals;

namespace KittyRef.Desktop.ViewModels.Components.Modals
{
    public abstract partial class PlaylistItemModalViewModel : ValidatorModalViewModel
    {
        private const int beatmap_lookup_delay = 500;
        private IPlaylistLookupController playlistLookupController { get; }
        public Func<PlaylistItemSetting, Task<bool>> Method { get; }
        public Ruleset[] ConvertTargets { get; } = [Ruleset.Taiko, Ruleset.Catch, Ruleset.Mania];

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required]
        [RegularExpression(@"^\d*$", ErrorMessage = "Invalid beatmap ID")]
        public partial string BeatmapId { get; set; } = string.Empty;

        public int? BeatmapIdValue { get; private set; }

        partial void OnBeatmapIdChanged(string value)
        {
            BeatmapIdValue = int.TryParse(value, out int id)
                ? id : null;

            _ = lookupAsync(BeatmapIdValue);
        }

        private CancellationTokenSource? lookupCts;

        private async Task lookupAsync(int? beatmapId)
        {
            lookupCts?.Cancel();

            if (beatmapId == null)
                return;

            var cts = lookupCts = new CancellationTokenSource();
            try
            {
                await Task.Delay(beatmap_lookup_delay, cts.Token);
                var beatmapDto = await playlistLookupController.Lookup(beatmapId.Value);
                cts.Token.ThrowIfCancellationRequested();
                MapRuleset = beatmapDto.OriginalRuleset;
            }
            catch (OperationCanceledException) when (lookupCts.IsCancellationRequested)
            {
            }
            catch (Exception)
            {
            }
        }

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

        partial void OnMapRulesetChanged(Ruleset? value)
        {
            if (value != Ruleset.Osu)
                ConvertEnabled = false;
            updateMods();
        }

        partial void OnConvertRulesetChanged(Ruleset? value) => updateMods();
        partial void OnFreestyleEnabledChanged(bool value) => updateMods();

        private void updateMods()
        {
            if (playedRuleset == null)
                return;

            RequiredModsSelection.Update(playedRuleset.Value, FreestyleEnabled);
            FreeModsSelection.Update(playedRuleset.Value);
        }

        public RequiredModsSelection RequiredModsSelection { get; private set; }
        public FreeModsSelection FreeModsSelection { get; private set; }

        public PlaylistItemModalViewModel(IPlaylistLookupController playlistLookupController, PlaylistItemSetting? playlistItemSetting,
            Func<PlaylistItemSetting, Task<bool>> method)
        {
            this.playlistLookupController = playlistLookupController;
            Method = method;

            RequiredModsSelection = new RequiredModsSelection();
            FreeModsSelection = new FreeModsSelection(RequiredModsSelection);
            if (playlistItemSetting != null)
            {
                RequiredModsSelection.Update(playlistItemSetting.Ruleset, playlistItemSetting.Freestyle);
                FreeModsSelection.Update(playlistItemSetting.Ruleset);

                BeatmapId = playlistItemSetting.BeatmapId.ToString();
                MapRuleset = playlistItemSetting.Ruleset;
                FreestyleEnabled = playlistItemSetting.Freestyle;

                RequiredModsSelection.SetMods(playlistItemSetting.RequiredMods);
                FreeModsSelection.SetMods(playlistItemSetting.AllowedMods);
            }
        }

        private bool canClose = true;
        protected override bool CanClose => canClose;

        protected override bool Validate()
        {
            if (!base.Validate())
                return false;

            return !RequiredModsSelection.HasErrors && (!FreeModsEnabled || !FreeModsSelection.HasErrors);
        }

        [RelayCommand]
        public async Task Confirm()
        {
            try
            {
                canClose = false;

                if (!Validate())
                    return;

                // We don't want that
                if (playedRuleset == null)
                    return;

                var playlistItem = new PlaylistItemSetting
                {
                    Ruleset = playedRuleset.Value,
                    BeatmapId = BeatmapIdValue!.Value,
                    RequiredMods = RequiredModsSelection.SelectedMods,
                    AllowedMods = FreeModsEnabled ? FreeModsSelection.SelectedMods : [],
                    Freestyle = FreestyleEnabled
                };

                if (await Method.Invoke(playlistItem))
                    Close();
            }
            finally
            {
                canClose = true;
            }
        }
    }
}
