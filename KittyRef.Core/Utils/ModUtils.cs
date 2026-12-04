using System.Collections.Generic;
using System.Linq;
using KittyRef.Core.Models.Mods;

namespace KittyRef.Core.Utils
{
    public static class ModUtils
    {
        public static IEnumerable<string> GetMods(this IEnumerable<Mod> mods) => mods.Select(m => m.Acronym).Order();

        public static string GetModsString(this IEnumerable<Mod> mods) => string.Join(" ", mods.GetMods());

        public static IEnumerable<string> GetModsWithSettings(this IEnumerable<Mod> mods) => mods.Select(m =>
        {
            string[] settings = m.Settings
                .Where(s => !s.IsDefault)
                .Select(s => $"{s.Label}: {s.ObjectValue}")
                .ToArray();

            if (settings.Length != 0)
                return $"{m.Acronym}({string.Join(", ", settings)})";

            return $"{m.Acronym}";
        }).Order();

        public static string GetModsStringWithSettings(this IEnumerable<Mod> mods) =>
            string.Join(" ", mods.GetModsWithSettings());
    }
}
