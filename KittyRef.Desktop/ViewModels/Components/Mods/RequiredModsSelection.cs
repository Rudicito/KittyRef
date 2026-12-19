using System.Collections.Generic;
using System.Linq;
using KittyRef.Core;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Mods;
using KittyRef.Desktop.Helpers;

namespace KittyRef.Desktop.ViewModels.Components.Mods
{
    public class RequiredModsSelection : ModsSelection
    {
        public RequiredModsSelection(Ruleset ruleset, bool freestyle)
            : base(getAvailableMods(ruleset, freestyle))
        {
        }

        public void Update(Ruleset ruleset, bool freestyle)
            => SetAvailableMods(getAvailableMods(ruleset, freestyle));

        private static IEnumerable<Mod> getAvailableMods(Ruleset ruleset, bool freestyle)
        {
            var modsRuleset = ModRegistry.GetForRuleset(ruleset);

            if (freestyle)
                return modsRuleset.Where(m => m.ValidForFreestyleAsRequiredMod).ToList();
            else
                return modsRuleset.Where(m => m.ValidForMultiplayer).ToList();
        }

        protected override List<string> ValidateMods(List<Mod> mods)
        {
            var errors = new List<string>();

            for (int i = 0; i < mods.Count; i++)
            {
                var mod = mods[i];
                var incompatibleMods = mods.Skip(i + 1).Where(mod.AreIncompatible).ToArray();

                if (incompatibleMods.Any())
                    errors.Add(createMessageIncompatibleError(mod, incompatibleMods));
            }

            return errors;
        }

        private static string createMessageIncompatibleError(Mod mod, IEnumerable<Mod> incompatibleMods)
            => $"{mod.Acronym} is incompatible with {StringHelper.JoinAnd(incompatibleMods.Select(m => m.Acronym).ToArray())}";
    }
}
