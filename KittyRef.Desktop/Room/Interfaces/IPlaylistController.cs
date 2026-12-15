using System.Collections.ObjectModel;
using System.ComponentModel;
using KittyRef.Core.Models;

namespace KittyRef.Desktop.Room.Interfaces
{
    public interface IPlaylistController : INotifyPropertyChanged
    {
        ObservableCollection<PlaylistItem> Playlist { get; }
    }
}
