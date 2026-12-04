using System;
using System.Collections.Generic;
using KittyRef.Core.Models.RoomEvents;
using KittyRef.Core.Utils;

namespace KittyRef.Core
{
    public class RoomEventLog
    {
        public IReadOnlyList<RoomEvent> Events => events;

        internal readonly SortedList<RoomEvent> events = new SortedList<RoomEvent>(Comparer<RoomEvent>.Default);

        internal Dictionary<int, List<RoomEvent>> userRoomEvents = new();
        internal Dictionary<int, List<RoomEvent>> beatmapRoomEvents = new();

        internal void add(params RoomEvent[] roomEvents)
        {
            foreach (var roomEvent in roomEvents)
            {
                if (roomEvent.UserIds.Count > 0)
                {
                    foreach (int id in roomEvent.UserIds)
                        addInternalDictionary(userRoomEvents, id, roomEvent);
                }

                if (roomEvent.BeatmapIds.Count > 0)
                {
                    foreach (int id in roomEvent.BeatmapIds)
                        addInternalDictionary(beatmapRoomEvents, id, roomEvent);
                }

                events.Add(roomEvent);
                EventAdded?.Invoke(roomEvent);
            }
        }

        private void addInternalDictionary<T>(Dictionary<T, List<RoomEvent>> dictionary, T key, RoomEvent roomEvent) where T : notnull
        {
            if (dictionary.TryGetValue(key, out List<RoomEvent>? roomEvents))
                roomEvents.Add(roomEvent);
            else
                dictionary.Add(key, [roomEvent]);
        }

        internal void resolveUser(RoomEvent roomEvent, int userId, string username)
        {
            roomEvent.resolve(new UserRef(userId), username);
            EventModified?.Invoke(roomEvent);
        }

        internal void resolveBeatmap(RoomEvent roomEvent, int beatmapId, string title)
        {
            roomEvent.resolve(new BeatmapRef(beatmapId), title);
            EventModified?.Invoke(roomEvent);
        }

        public event Action<RoomEvent>? EventAdded;
        public event Action<RoomEvent>? EventModified;
    }
}
