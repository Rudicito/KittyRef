using KittyRef.Core.Models;
using KittyRef.Core.Referee.Models.Mapping;
using osu.NET.Models.Beatmaps;

namespace KittyRef.Core.Api.Models
{
    public class BeatmapDto
    {
        public required int Id { get; init; }
        public required string Title { get; init; }
        public required string Url { get; init; }
        public required Ruleset OriginalRuleset { get; init; }
    }

    public static class BeatmapDtoUtils
    {
        public static BeatmapDto FromOsuNet(this BeatmapExtended beatmap)
        {
            return new BeatmapDto
            {
                Id = beatmap.Id,
                Title = beatmap.GetTitle(),
                Url = beatmap.Url,
                OriginalRuleset = beatmap.Ruleset.ToRulesetFromOsuNet()
            };
        }

        public static string GetTitle(this BeatmapExtended b)
        {
            // This shouldn't be possible but I dunno just in case
            if (b.Set == null)
                return b.Id.ToString();

            return $"{b.Set.Artist} - {b.Set.Title} [{b.Version}]";
        }
    }
}
