using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Models;

namespace KittyRef.Desktop.ViewModels.Components.Mods
{
    public partial class ModsViewModel : ViewModelBase
    {
        [ObservableProperty]
        public partial Ruleset Ruleset { get; set; }

        [ObservableProperty]
        public partial bool FreestyleEnabled { get; set; } = false;

        [ObservableProperty]
        public partial bool FreeModsEnabled { get; set; } = false;

        partial void OnRulesetChanged(Ruleset value)
        {
            RequiredModsSelection.Update(value, FreestyleEnabled);
            FreeModsSelection.Update(value);
        }

        partial void OnFreestyleEnabledChanged(bool value)
        {
            RequiredModsSelection.Update(Ruleset, value);
        }

        public RequiredModsSelection RequiredModsSelection { get; private set; }
        public FreeModsSelection FreeModsSelection { get; private set; }

        public ModsViewModel(PlaylistItem playlistItem)
        {
            Ruleset = playlistItem.Ruleset;
            FreestyleEnabled = playlistItem.Freestyle;

            RequiredModsSelection = new RequiredModsSelection(Ruleset, FreestyleEnabled);
            FreeModsSelection = new FreeModsSelection(Ruleset, RequiredModsSelection);
        }
    }
}
