using osu.NET.Models.Beatmaps;

namespace KittyRef.Core.Utils
{
    public static class BeatmapUtils
    {
        public static string GetTitle(this BeatmapExtended b)
            => $"{b.Set!.Artist} - {b.Set!.Title} [{b.Version}]";
    }
}
