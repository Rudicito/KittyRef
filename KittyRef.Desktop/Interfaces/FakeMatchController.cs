using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Models;
using KittyRef.Core.RoomInterfaces;

namespace KittyRef.Desktop.Interfaces
{
    public partial class FakeMatchController : ObservableObject, IMatchController
    {
        [ObservableProperty] public partial MatchState MatchState { get; set; }
        [ObservableProperty] public partial Countdown? MatchStartCountdown { get; set; }

        public Task<bool> StartMatch(int duration) => Task.FromResult(true);
        public Task<bool> StopMatchCountdown()     => Task.FromResult(true);
        public Task<bool> AbortMatch()             => Task.FromResult(true);
    }
}
