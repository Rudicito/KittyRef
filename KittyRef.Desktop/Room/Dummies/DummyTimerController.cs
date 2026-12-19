using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Models;
using KittyRef.Desktop.Room.Interfaces;

namespace KittyRef.Desktop.Room.Dummies
{
    public partial class DummyTimerController : ObservableObject, ITimerController
    {
        [ObservableProperty] public partial Countdown? TimerCountdown { get; set; }

        public Task<bool> StartTimer(int duration = 30, string? reason = null) => Task.FromResult(true);

        public Task<bool> StopTimer() => Task.FromResult(true);
    }
}
