// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;
using McMaster.Extensions.CommandLineUtils;
using osu.Framework.Bindables;
using osu.Game.Configuration;
using osu.Game.Extensions;
using osu.Game.Rulesets;
using osu.Game.Rulesets.Mods;
using Scriban;

namespace KittyRef.Generators.Commands
{
    /// <summary>
    /// Based on https://github.com/ppy/osu-tools/blob/master/PerformanceCalculator/Difficulty/ModsCommand.cs
    /// </summary>
    [Command(Name = "mods", Description = "Generate C# classes of osu! mods")]
    public class ModsCommand
    {
        [Option("-o|--output <DIR>", "Output directory", CommandOptionType.SingleValue)]
        public string OutputDir { get; set; } = "Generated/Mods";

        private const string mod_path_file = "Templates/mod.sbn";
        private readonly Template modTemplate = Template.Parse(File.ReadAllText(mod_path_file), mod_path_file);

        private const string mod_catalog_path_file = "Templates/mod_catalog.sbn";
        private readonly Template modCatalogTemplate = Template.Parse(File.ReadAllText(mod_catalog_path_file), mod_catalog_path_file);

        [UsedImplicitly]
        private int OnExecute()
        {
            string dir = Path.Combine(OutputDir);

            if (Directory.Exists(dir))
                Directory.Delete(dir, recursive: true);

            Directory.CreateDirectory(dir);

            var allRulesets = Enumerable.Range(0, ILegacyRuleset.MAX_LEGACY_RULESET_ID + 1)
                .Select(LegacyHelper.GetRulesetFromLegacyId);

            Dictionary<Ruleset, Mod[]> modsByRuleset = [];
            foreach (var ruleset in allRulesets)
            {
                var rulesetAllMods = ruleset.CreateAllMods().ToArray();
                getDefinitionsForRuleset(ruleset, rulesetAllMods);
                modsByRuleset.Add(ruleset, rulesetAllMods);
            }

            createCatalogFile(modsByRuleset);

            return 0;
        }

        private void getDefinitionsForRuleset(Ruleset ruleset, Mod[] allMods)
        {
            string rulesetName = getRulesetName(ruleset);
            string dir = Path.Combine(OutputDir, "Rulesets/" + rulesetName);

            Directory.CreateDirectory(dir);

            var mods = allMods.Select(mod => new
            {
                Ruleset = rulesetName,
                ClassName = getModClassName(ruleset, mod),
                mod.Acronym,
                mod.Name,
                Description = mod.Description.ToString(),
                Type = mod.Type.ToString().ToPascalCase(),
                Settings = getSettingsDefinitions(mod),
                IncompatibleMods = getAllImplementations(mod.IncompatibleMods),
                RequiresConfiguration = mod.RequiresConfiguration.ToString().ToLowerInvariant(),
                UserPlayable = mod.UserPlayable.ToString().ToLowerInvariant(),
                ValidForMultiplayer = mod.ValidForMultiplayer.ToString().ToLowerInvariant(),
                ValidForFreestyleAsRequiredMod = mod.ValidForFreestyleAsRequiredMod.ToString().ToLowerInvariant(),
                ValidForMultiplayerAsFreeMod = mod.ValidForMultiplayerAsFreeMod.ToString().ToLowerInvariant(),
                AlwaysValidForSubmission = mod.AlwaysValidForSubmission.ToString().ToLowerInvariant(),
                Ranked = mod.Ranked.ToString().ToLowerInvariant()
            });

            foreach (var mod in mods) createClassFile(mod);
            return;

            void createClassFile(dynamic mod)
            {
                string result = modTemplate.Render(new {m = mod});

                string path = Path.Combine(dir, $"{mod.ClassName}.cs");
                File.WriteAllText(path, result.ReplaceLineEndings("\n"));
            }

            IEnumerable<string> getAllImplementations(Type[] incompatibleTypes)
            {
                foreach (var mod in allMods)
                {
                    if (incompatibleTypes.Any(t => t.IsInstanceOfType(mod)))
                        yield return getModClassName(ruleset, mod);
                }
            }

            IEnumerable<dynamic> getSettingsDefinitions(Mod mod)
            {
                var sourceProperties = mod.GetSettingsSourceProperties();

                foreach (var (settingsSource, propertyInfo) in sourceProperties)
                {
                    object? bindable = propertyInfo.GetValue(mod);

                    Debug.Assert(bindable != null);

                    string name = propertyInfo.Name.ToSnakeCase();
                    string label = settingsSource.Label.ToString();
                    string description = settingsSource.Description.ToString();

                    string type;

                    switch (bindable)
                    {
                        case DifficultyBindable bd:
                            type = getModSettingString<float>(name, label, description, bd.MinValue + (bd.MaxValue - bd.MinValue) / 2,
                                bd.ExtendedMinValue ?? bd.MinValue, bd.ExtendedMaxValue ?? bd.MaxValue,
                                getPrecisionDifficultyBindable(bd), false, false);
                            break;

                        case BindableNumber<double> bd:
                            type = getModSettingString<double>(name, label, description, bd.Default, bd.MinValue,
                                bd.MaxValue, bd.Precision, false, false);
                            break;

                        case BindableNumber<float> bd:
                            type = getModSettingString<float>(name, label, description, bd.Default, bd.MinValue,
                                bd.MaxValue, bd.Precision, false, false);
                            break;

                        case BindableNumber<int> bd:
                            type = getModSettingString<int>(name, label, description, bd.Default, bd.MinValue,
                                bd.MaxValue, bd.Precision, true, false);
                            break;

                        case BindableNumber<long> bd:
                            type = getModSettingString<long>(name, label, description, bd.Default, bd.MinValue,
                                bd.MaxValue, bd.Precision, true, false);
                            break;

                        case IBindable<double> bd:
                            type = getModSettingString<double>(name, label, description, bd.Default, double.MinValue,
                                double.MaxValue, null, false, false);
                            break;

                        case IBindable<double?> bd:
                            type = getModSettingString(name, label, description, bd.Default, double.MinValue,
                                double.MaxValue, null, false, true);
                            break;

                        case IBindable<float> bd:
                            type = getModSettingString<float>(name, label, description, bd.Default, float.MinValue,
                                float.MaxValue, null, false, false);
                            break;

                        case IBindable<float?> bd:
                            type = getModSettingString(name, label, description, bd.Default, float.MinValue,
                                float.MaxValue, null, false, true);
                            break;

                        case IBindable<int> bd:
                            type = getModSettingString<int>(name, label, description, bd.Default, int.MinValue,
                                int.MaxValue, null, true, false);
                            break;

                        case IBindable<int?> bd:
                            type = getModSettingString(name, label, description, bd.Default, int.MinValue,
                                int.MaxValue, null, true, true);
                            break;

                        case IBindable<long> bd:
                            type = getModSettingString<long>(name, label, description, bd.Default, long.MinValue,
                                long.MaxValue, null, true, false);
                            break;

                        case IBindable<long?> bd:
                            type = getModSettingString(name, label, description, bd.Default, long.MinValue,
                                long.MaxValue, null, true, true);
                            break;

                        case IBindable<bool> bd:
                            type = $"BoolSetting(\"{name}\", \"{label}\", \"{description}\", {bd.Default.ToString().ToLowerInvariant()})";
                            break;

                        case IBindable<bool?>:
                            throw new NotSupportedException("bool? bindable type is not supported");

                        case IBindable<string> bd:
                            string defaultValue = bd.Default ?? throw new NotSupportedException("string? bindable type is not supported");
                            type = $"StringSetting(\"{name}\", \"{label}\", \"{description}\", \"{defaultValue}\")";
                            break;

                        default:
                            var bdP = bindable.GetType().GetInterface("IBindable`1");
                            if (bdP == null)
                                throw new Exception("Bindable was expected");

                            var bdType = bdP.GenericTypeArguments.FirstOrDefault();

                            if (!(bdType?.IsEnum ?? false))
                                throw new NotSupportedException($"{bdType} bindable type is not supported");

                            var enumValueList = bdType.GetEnumNames().ToList();
                            string enumDefault = bdP.GetProperty("Default")!.GetValue(bindable)!.ToString()!;
                            string enumValueStringList = string.Join(", ", enumValueList.Select(s => $"\"{s}\""));

                            type = $"ChoiceSetting(\"{name}\", \"{label}\", \"{description}\", \"{enumDefault}\", [{enumValueStringList}])";
                            break;
                    }

                    yield return new
                    {
                        TypeMethod = type,
                    };
                }
            }
        }

        private static string getModSettingString<T>(
            string name,
            string label,
            string description,
            T? @default,
            T? minValue,
            T? maxValue,
            T? precision,
            bool isInteger,
            bool canBeNull
        ) where T : struct
        {
            return $"NumberSetting(\"{name}\", \"{label}\", \"{description}\", {fmt(@default)}, {fmt(minValue)}, {fmt(maxValue)}, {fmt(precision)}, {isInteger.ToString().ToLowerInvariant()}, {canBeNull.ToString().ToLowerInvariant()})";
        }

        private static string fmt<T>(T? value) where T : struct
        {
            if (value == null) return "null";

            object v = value.Value switch
            {
                double d => Math.Round(d, 6),
                float f => MathF.Round(f, 6),
                _ => value.Value
            };

            return Convert.ToString(v, CultureInfo.InvariantCulture)!;
        }

        private static readonly FieldInfo current_number_field =
            typeof(DifficultyBindable).GetField("CurrentNumber",
                BindingFlags.Instance | BindingFlags.NonPublic)!;

        private static float getPrecisionDifficultyBindable(DifficultyBindable db)
        {
            var current = (BindableFloat)current_number_field.GetValue(db)!;
            return current.Precision;
        }

        private void createCatalogFile(Dictionary<Ruleset, Mod[]> modsByRuleset)
        {
            var modsNames = modsByRuleset.SelectMany(mr =>
            {
                var mods = mr.Value.Select(m => getModClassName(mr.Key, m));
                return mods;
            }).Order().ToList();

            string result = modCatalogTemplate.Render(new {ModsNames = modsNames});

            string path = Path.Combine(OutputDir, "ModCatalog.cs");
            File.WriteAllText(path, result.ReplaceLineEndings("\n"));
        }

        private string getModClassName(Ruleset ruleset, Mod mod)
        {
            string originalModName = mod.GetType().Name;
            string rulesetName = getRulesetName(ruleset);
            string modNameWithoutRulesetName = originalModName.Replace(rulesetName, "");

            return rulesetName + modNameWithoutRulesetName;
        }

        private string getRulesetName(Ruleset ruleset) => ruleset.GetType().Name.Replace("Ruleset", string.Empty);
    }
}
