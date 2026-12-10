using System.ComponentModel;
using System.Threading.Tasks;
using KittyRef.Core.Models;

namespace KittyRef.Core.RoomInterfaces
{
    public interface ITimerController : INotifyPropertyChanged
    {
        Countdown? TimerCountdown { get; }

        Task<bool> StartTimer(int duration = 30, string? reason = null);
        Task<bool> StopTimer();
    }
}
