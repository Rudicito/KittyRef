using System;
using System.Collections.Generic;
using System.Linq;
using KittyRef.Core;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Mods;
using KittyRef.Desktop.Helpers;

namespace KittyRef.Desktop.ViewModels.Components.Mods
{
    public class FreeModsSelection : ModsSelection, IDisposable
    {
        private readonly RequiredModsSelection requiredModsSelection;
        private IReadOnlyList<Mod> requiredSelectedMods => requiredModsSelection.SelectedMods;

        public FreeModsSelection(Ruleset ruleset, RequiredModsSelection requiredModsSelection)
            : base(getAvailableMods(ruleset))
        {
            this.requiredModsSelection = requiredModsSelection;
            requiredModsSelection.SelectionChanged += RequiredModsSelectionOnSelectionChanged;
        }

        private void RequiredModsSelectionOnSelectionChanged()
        {
            Refresh();
        }

        public void Update(Ruleset ruleset)
            => SetAvailableMods(getAvailableMods(ruleset));

        private static IEnumerable<Mod> getAvailableMods(Ruleset ruleset)
        {
            var modsRuleset = ModRegistry.GetForRuleset(ruleset);
            return modsRuleset.Where(m => m.ValidForMultiplayerAsFreeMod);
        }

        protected override List<string> ValidateMods(List<Mod> mods)
        {
            var errors = new List<string>();

            foreach (var mod in mods)
            {
                if (requiredSelectedMods.Any(r => r.Acronym == mod.Acronym))
                {
                    errors.Add($"{mod.Acronym} is already a required mod");
                    continue;
                }

                var incompatibleMods = requiredSelectedMods.Where(mod.AreIncompatible).ToArray();

                if (incompatibleMods.Length != 0)
                    errors.Add(createMessageIncompatibleError(mod, incompatibleMods));
            }

            return errors;
        }

        private static string createMessageIncompatibleError(Mod mod, IEnumerable<Mod> incompatibleMods)
            => $"{mod.Acronym} is incompatible with required {StringHelper.JoinAnd(incompatibleMods.Select(m => m.Acronym).ToArray())}";

        public void Dispose()
        {
            requiredModsSelection.SelectionChanged -= RequiredModsSelectionOnSelectionChanged;
        }
    }
}
