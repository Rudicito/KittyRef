using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Mods;
using KittyRef.Desktop.Helpers;

namespace KittyRef.Desktop.ViewModels.Components
{
    public partial class ModsSelection : ViewModelBase
    {
        [ObservableProperty]
        public partial string ModsText { get; set; } = string.Empty;

        private readonly List<Mod> selectedMods = new();

        private readonly List<Mod> availableMods;

        public ModsSelection(Ruleset ruleset, ModSelectionType modSelectionType, bool freestyle)
        {
            var modsRuleset = ModRegistry.GetForRuleset(ruleset);

            switch (modSelectionType)
            {
                case ModSelectionType.RequiredMods:
                    if (freestyle)
                        availableMods = modsRuleset.Where(m => m.ValidForFreestyleAsRequiredMod).ToList();
                    else
                        availableMods = modsRuleset.Where(m => m.ValidForMultiplayer).ToList();
                    break;

                case ModSelectionType.FreeMods:
                    availableMods = modsRuleset.Where(m => m.ValidForMultiplayerAsFreeMod).ToList();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(modSelectionType), modSelectionType, null);
            }
        }

        partial void OnModsTextChanged(string value)
        {
            var modsAcronymInput = value.Split(" ", StringSplitOptions.RemoveEmptyEntries).Select(s => s.ToUpperInvariant());

            List<Mod> mods = [];
            List<string> modsErrors = [];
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

            foreach (var mod in mods)
            {
                var incompatibleMods = mods.Where(m => m.GetType() != mod.GetType() && mod.IncompatibleMods.Any(t => t.IsInstanceOfType(m))).ToArray();
                //todo: will show DT is incompatible with HT, HT is incompatible with DT
                if (incompatibleMods.Any())
                    modsErrors.Add($"{mod.Acronym} is incompatible with {StringHelper.JoinAnd(incompatibleMods.Select(m => m.Acronym).ToArray())}");
            }

            if (modsErrors.Any())
            {
                //todo: add error messages meow
                return;
            }

            var modsRemoved = selectedMods.ExceptBy(mods.Select(m => m.Acronym), m => m.Acronym).ToList();
            var modsAdded = mods.ExceptBy(selectedMods.Select(m => m.Acronym), m => m.Acronym).ToList();

            foreach (var mod in modsRemoved)
                selectedMods.Remove(mod);

            selectedMods.AddRange(modsAdded);
        }
    }

    public enum ModSelectionType
    {
        RequiredMods,
        FreeMods
    }
}
