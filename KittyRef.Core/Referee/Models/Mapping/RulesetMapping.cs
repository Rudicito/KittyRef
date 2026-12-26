using System;
using KittyRef.Core.Models;

namespace KittyRef.Core.Referee.Models.Mapping
{
    public static class RulesetMapping
    {
        public static Ruleset ToRulesetFromInt(int rulesetId)
        {
            return rulesetId switch
            {
                0 => Ruleset.Osu,
                1 => Ruleset.Taiko,
                2 => Ruleset.Catch,
                3 => Ruleset.Mania,
                _ => throw new ArgumentException($"Invalid ruleset ID provided : {rulesetId}")
            };
        }

        public static Ruleset ToRulesetFromOsuNet(this osu.NET.Enums.Ruleset ruleset)
        {
            return ruleset switch
            {
                osu.NET.Enums.Ruleset.Osu => Ruleset.Osu,
                osu.NET.Enums.Ruleset.Taiko => Ruleset.Taiko,
                osu.NET.Enums.Ruleset.Catch=> Ruleset.Catch,
                osu.NET.Enums.Ruleset.Mania => Ruleset.Mania,
                _ => throw new ArgumentException($"Invalid ruleset enum from osu.NET provided : {ruleset}")
            };
        }

        public static int FromRuleset(this Ruleset ruleset)
        {
            return ruleset switch
            {
                Ruleset.Osu => 0,
                Ruleset.Taiko => 1,
                Ruleset.Catch => 2,
                Ruleset.Mania => 3,
                _ => throw new ArgumentException($"Invalid ruleset enum provided : {ruleset}")
            };
        }
    }
}
