using System;
using System.Collections.Generic;
using System.Linq;

namespace KittyRef.Core.Models
{
    public record PlayerMove(int UserId, int FromSlot, int ToSlot);

    public class RoomSlots
    {
        private readonly int?[] slots;

        public RoomSlots(IEnumerable<int?> slots) => this.slots = slots.ToArray();

        public int Count => slots.Length;

        /// <summary>
        /// The user in this slot, or null if empty.
        /// </summary>
        public int? this[int slot] => slots[slot];

        /// <summary>
        /// The slot of a user, or null if they have none.
        /// </summary>
        public int? SlotOf(int userId)
        {
            int index = Array.IndexOf(slots, userId);
            return index < 0 ? null : index;
        }

        /// <summary>
        /// Users present in both layouts but in a different slot.
        /// </summary>
        public static IEnumerable<PlayerMove> GetMoves(RoomSlots old, RoomSlots current)
        {
            if (old.Count != current.Count)
                yield break;

            for (int i = 0; i < current.Count; i++)
            {
                if (current[i] is { } userId && old.SlotOf(userId) is { } from && from != i)
                    yield return new PlayerMove(userId, from, i);
            }
        }
    }
}
