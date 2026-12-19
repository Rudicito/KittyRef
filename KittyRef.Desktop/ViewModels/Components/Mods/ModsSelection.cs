using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Models.Mods;

namespace KittyRef.Desktop.ViewModels.Components.Mods
{
    public abstract partial class ModsSelection : ViewModelBase
    {
        [ObservableProperty]
        public partial string ModsText { get; set; } = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasErrors), nameof(ErrorText))]
        private partial List<string> errors { get; set; } = [];

        public bool HasErrors => errors.Count > 0;
        public string ErrorText => string.Join("\n", errors);

        private readonly List<Mod> selectedMods = new();
        public IReadOnlyList<Mod> SelectedMods => selectedMods;

        private List<Mod> availableMods;

        public event Action? SelectionChanged;

        protected ModsSelection(IEnumerable<Mod> mods)
        {
            availableMods = mods.ToList();
        }

        protected void SetAvailableMods(IEnumerable<Mod> mods)
        {
            availableMods = mods.ToList();

            selectedMods.Clear();
            SelectionChanged?.Invoke();

            Refresh();
        }

        partial void OnModsTextChanged(string value)
        {
            updateMods(value);
        }

        protected void Refresh() => updateMods(ModsText);

        private void updateMods(string modsString)
        {
            List<string> modsErrors = [];
            var mods = parseMods(modsString, modsErrors);

            modsErrors.AddRange(ValidateMods(mods));

            errors = modsErrors;
            if (HasErrors)
                return;

            selectedMods.RemoveAll(s => !mods.Exists(m => m.Acronym == s.Acronym));
            selectedMods.AddRange(mods.ExceptBy(selectedMods.Select(m => m.Acronym), m => m.Acronym));
            SelectionChanged?.Invoke();
        }

        private List<Mod> parseMods(string modsString, List<string> modsErrors)
        {
            var mods = new List<Mod>();
            var modsAcronymInput = modsString.Split(" ", StringSplitOptions.RemoveEmptyEntries).Select(s => s.ToUpperInvariant());

            foreach (string modAcronym in modsAcronymInput)
            {
                var mod = availableMods.FirstOrDefault(m => m.Acronym == modAcronym);

                if (mod != null)
                {
                    if (mods.Any(m => m.Acronym == modAcronym))
                    {
                        modsErrors.Add($"Duplicated mod : {modAcronym}");
                        continue;
                    }

                    mods.Add(mod.Clone());
                }
                else
                    modsErrors.Add($"Unknown mod : {modAcronym}");
            }

            return mods;
        }

        protected abstract List<string> ValidateMods(List<Mod> mods);
    }
}
