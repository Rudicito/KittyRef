using System.Threading.Tasks;
using KittyRef.Core.Api.Models;

namespace KittyRef.Desktop.Room.Interfaces
{
    public interface IPlaylistLookupController
    {
        Task<BeatmapDto?> Lookup(int beatmapId);
    }
}
