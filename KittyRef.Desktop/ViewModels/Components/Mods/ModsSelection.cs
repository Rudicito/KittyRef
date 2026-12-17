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

        private readonly List<Mod> selectedMods = new();
        public IReadOnlyList<Mod> SelectedMods => selectedMods;

        private readonly List<Mod> availableMods;

        public event Action? SelectionChanged;

        protected ModsSelection(IEnumerable<Mod> mods)
        {
            availableMods = mods.ToList();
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

            if (modsErrors.Count != 0)
            {
                //todo: add error messages meow
                return;
            }

            selectedMods.RemoveAll(s => !mods.Exists(m => m.Acronym == s.Acronym));
            selectedMods.AddRange(mods.ExceptBy(selectedMods.Select(m => m.Acronym), m => m.Acronym));
            SelectionChanged?.Invoke();
        }

        private List<Mod> parseMods(string modsString, List<string> errors)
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
                        errors.Add($"Duplicated mod : {modAcronym}");
                        continue;
                    }

                    mods.Add(mod.Clone());
                }
                else
                    errors.Add($"Unknown mod : {modAcronym}");
            }

            return mods;
        }

        protected abstract List<string> ValidateMods(List<Mod> mods);
    }
}
