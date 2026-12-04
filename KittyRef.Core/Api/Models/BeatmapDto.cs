using osu.NET.Models.Beatmaps;

namespace KittyRef.Core.Api.Models
{
    public class BeatmapDto
    {
        public required int Id { get; init; }
        public required string Title { get; init; }
        public required string Url { get; init; }
    }

    public static class BeatmapDtoUtils
    {
        public static BeatmapDto FromOsuNet(this BeatmapExtended beatmap)
        {
            return new BeatmapDto
            {
                Id = beatmap.Id,
                Title = beatmap.GetTitle(),
                Url = beatmap.Url
            };
        }

        public static string GetTitle(this BeatmapExtended b)
            => $"{b.Set!.Artist} - {b.Set!.Title} [{b.Version}]";
    }
}
