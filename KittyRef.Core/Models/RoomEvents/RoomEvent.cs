using System.Collections.Generic;
using System.Linq;

namespace KittyRef.Core.Models.RoomEvents
{
    public class RoomEvent
    {
        public string Message { get; private set; } = null!;
        private readonly string template;
        private readonly RoomEventRef[] refs;
        private readonly string[] texts;

        public IReadOnlyList<int> UserIds { get; }
        public IReadOnlyList<int> BeatmapIds { get; }

        public RoomEvent(string template, params RoomEventRef[] refs)
        {
            this.template = template;
            this.refs = refs;

            UserIds = refs.Where(r => r is UserRef).Select(r => r.Id).ToArray();
            BeatmapIds = refs.Where(r => r is BeatmapRef).Select(r => r.Id).ToArray();

            texts = refs.Select(r => r switch
            {
                UserRef u => u.UserId.ToString(),
                BeatmapRef b => b.BeatmapId.ToString()
            }).ToArray();

            render();
        }

        private void render() => Message = string.Format(template, texts);

        internal void resolve(RoomEventRef reference, string value)
        {
            bool modified = false;

            for (int i = 0; i < refs.Length; i++)
            {
                if (refs[i].Value == reference.Value)
                {
                    modified = true;
                    texts[i] = value;
                }
            }

            if (modified)
                render();
        }
    }
}
