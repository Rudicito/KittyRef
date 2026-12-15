using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Models;
using KittyRef.Desktop.Room.Interfaces;

namespace KittyRef.Desktop.Room.Dummies
{
    public class DummyPlaylistController : ObservableObject, IPlaylistController
    {
        public ObservableCollection<PlaylistItem> Playlist { get; } = [new PlaylistItem()];
    }
}
