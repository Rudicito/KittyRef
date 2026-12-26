using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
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
    //todo: make the modal work even with the osu! api dead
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

        private int? resolvedBeatmapId;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ConfirmButtonEnabled))]
        public partial bool IsLookingUp { get; private set; }

        private async Task lookupAsync(int? beatmapId)
        {
            lookupCts?.Cancel();
            resolvedBeatmapId = null;

            if (beatmapId == null)
            {
                resolvedBeatmapId = null;
                OriginalRuleset = null;
                IsLookingUp = false;
                return;
            }

            var cts = lookupCts = new CancellationTokenSource();
            IsLookingUp = true;

            try
            {
                await Task.Delay(beatmap_lookup_delay, cts.Token);
                var beatmapDto = await playlistLookupController.Lookup(beatmapId.Value);
                cts.Token.ThrowIfCancellationRequested();

                if (beatmapDto == null)
                {
                    resolvedBeatmapId = null;
                    OriginalRuleset = null;
                    return;
                }

                resolvedBeatmapId = beatmapId;
                OriginalRuleset = beatmapDto.OriginalRuleset;
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
            }
            finally
            {
                if (lookupCts == cts)
                    IsLookingUp = false;
            }
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConvert))]
        [NotifyPropertyChangedFor(nameof(ConfirmButtonEnabled))]
        public partial Ruleset? OriginalRuleset { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ConfirmButtonEnabled))]
        public partial bool ConvertEnabled { get; set; } = false;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ConfirmButtonEnabled))]
        public partial Ruleset? ConvertRuleset { get; set; }

        public bool CanConvert => OriginalRuleset == Ruleset.Osu;

        private Ruleset? playedRuleset => ConvertEnabled ? ConvertRuleset : OriginalRuleset;

        [ObservableProperty]
        public partial bool FreestyleEnabled { get; set; } = false;

        [ObservableProperty]
        public partial bool FreeModsEnabled { get; set; } = false;

        partial void OnOriginalRulesetChanged(Ruleset? value)
        {
            if (value != Ruleset.Osu)
                ConvertEnabled = false;
            updateMods();
        }

        partial void OnConvertEnabledChanged(bool value) => updateMods();
        partial void OnConvertRulesetChanged(Ruleset? value) => updateMods();
        partial void OnFreestyleEnabledChanged(bool value) => updateMods();

        private (Ruleset Ruleset, bool FreestyleEnabled)? lastContext;

        private void updateMods()
        {
            if (playedRuleset == null)
                return;

            var context = (playedRuleset.Value, FreestyleEnabled);

            if (context == lastContext)
                return;

            lastContext = context;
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
                BeatmapId = playlistItemSetting.BeatmapId.ToString();
                resolvedBeatmapId = playlistItemSetting.BeatmapId;
                FreestyleEnabled = playlistItemSetting.Freestyle;
                FreeModsEnabled = playlistItemSetting.AllowedMods.Any();

                if (playlistItemSetting.OriginalRuleset == Ruleset.Osu && playlistItemSetting.Ruleset != Ruleset.Osu)
                {
                    ConvertRuleset = playlistItemSetting.Ruleset;
                    ConvertEnabled = true;
                }

                OriginalRuleset = playlistItemSetting.OriginalRuleset;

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

        public bool ConfirmButtonEnabled => !IsLookingUp && playedRuleset != null && resolvedBeatmapId != null;

        [RelayCommand]
        public async Task Confirm()
        {
            try
            {
                canClose = false;

                if (!Validate())
                    return;

                if (!ConfirmButtonEnabled)
                    return;

                var playlistItem = new PlaylistItemSetting
                {
                    Ruleset = playedRuleset!.Value,
                    BeatmapId = resolvedBeatmapId!.Value,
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
