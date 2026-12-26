using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Models.Mods;

namespace KittyRef.Desktop.ViewModels.Components.Mods
{
    public abstract partial class ModsSelection : ObservableObject
    {
        private string modsText = string.Empty;

        public string ModsText
        {
            get => modsText;
            set
            {
                if (SetProperty(ref modsText, value))
                    updateMods(value);
            }
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasErrors), nameof(ErrorText))]
        private partial List<string> errors { get; set; } = [];

        public bool HasErrors => errors.Count > 0;
        public string ErrorText => string.Join("\n", errors);

        private readonly List<Mod> selectedMods = new();
        public IReadOnlyList<Mod> SelectedMods => selectedMods;

        private List<Mod> availableMods = [];

        public event Action? SelectionChanged;

        protected void SetAvailableMods(IEnumerable<Mod> mods)
        {
            availableMods = mods.ToList();
            Refresh();
        }

        public void SetMods(IEnumerable<Mod> mods)
        {
            var modsList = mods.ToList();

            bool allAvailableMods = modsList.All(m =>
                availableMods.Any(am => am.GetType() == m.GetType()));

            if (!(allAvailableMods && ValidateMods(modsList).Count == 0))
                return;

            selectedMods.Clear();
            selectedMods.AddRange(modsList.Select(m => m.CloneWithSettings()));

            modsText = string.Join(" ", modsList.OrderBy(m => m.Acronym, StringComparer.InvariantCulture)
                .Select(m => m.Acronym));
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
