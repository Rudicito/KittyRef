namespace KittyRef.Core.Models.RoomEvents
{
    public record UserRef(int UserId);
    public record BeatmapRef(int BeatmapId);

    public union RoomEventRef(UserRef, BeatmapRef)
    {
        public int Id => this switch
        {
            UserRef userRef => userRef.UserId,
            BeatmapRef beatmapRef => beatmapRef.BeatmapId,
        };
    }
}
