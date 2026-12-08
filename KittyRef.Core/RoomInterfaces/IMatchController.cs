using System.ComponentModel;
using System.Threading.Tasks;
using KittyRef.Core.Models;

namespace KittyRef.Core.RoomInterfaces
{
    public interface IMatchController : INotifyPropertyChanged
    {
        MatchState MatchState { get; }

        Countdown? MatchStartCountdown { get; }

        Task<bool> StartMatch(int duration);
        Task<bool> StopMatchCountdown();
        Task<bool> AbortMatch();
    }
}
