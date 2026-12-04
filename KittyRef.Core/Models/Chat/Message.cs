using System;
using System.Collections.Generic;
using System.Threading;

namespace KittyRef.Core.Models.Chat
{
    public class Message : IComparable<Message>, IEquatable<Message>
    {
        public long? Id { get; internal init; }
        public string Uuid { get; internal init; } = string.Empty;
        public int UserId { get; internal init; }
        public string? Username { get; internal set; }
        public string Content { get; internal init; } = string.Empty;
        public DateTimeOffset Timestamp { get; internal init; }

        /// <summary>
        /// The text that is displayed in chat.
        /// </summary>
        public string DisplayContent { get; internal set; } = string.Empty;

        /// <summary>
        /// The links found in this message.
        /// </summary>
        /// <remarks>The <see cref="Link"/>s' <see cref="Index"/> and <see cref="Link.Length"/>s are according to <see cref="DisplayContent"/></remarks>
        public List<Link> Links = [];

        private static long constructionOrderStatic;
        private readonly long constructionOrder;

        public Message()
        {
            constructionOrder = Interlocked.Increment(ref constructionOrderStatic);
        }

        public int CompareTo(Message? other)
        {
            if (other is null) return 1;

            if (Id.HasValue && other.Id.HasValue)
                return Id.Value.CompareTo(other.Id.Value);

            int timestampComparison = Timestamp.CompareTo(other.Timestamp);

            if (timestampComparison != 0)
                return timestampComparison;

            // Timestamp might not be accurate enough to make a stable sorting decision.
            return constructionOrder.CompareTo(other.constructionOrder);
        }

        public virtual bool Equals(Message? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return Id.HasValue && Id == other.Id;
        }

        public override bool Equals(object? obj) => Equals(obj as Message);

        public override int GetHashCode() => Id.GetHashCode();
    }
}
