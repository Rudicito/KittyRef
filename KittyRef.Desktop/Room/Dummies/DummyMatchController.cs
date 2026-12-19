using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Models;
using KittyRef.Desktop.Room.Interfaces;

namespace KittyRef.Desktop.Room.Dummies
{
    public partial class DummyMatchController : ObservableObject, IMatchController
    {
        [ObservableProperty] public partial MatchState MatchState { get; set; }
        [ObservableProperty] public partial Countdown? MatchStartCountdown { get; set; }

        public Task<bool> StartMatch(int duration) => Task.FromResult(true);
        public Task<bool> StopMatchCountdown()     => Task.FromResult(true);
        public Task<bool> AbortMatch()             => Task.FromResult(true);
    }
}
