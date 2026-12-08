using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Core.Models;
using KittyRef.Core.RoomInterfaces;

namespace KittyRef.Desktop.ViewModels.Components
{
    public partial class MatchControlViewModel : ViewModelBase, IDisposable
    {
        [ObservableProperty]
        public partial int DurationText { get; set; } = 10;

        [ObservableProperty]
        public partial bool ButtonEnabled { get; set; } = true;

        [ObservableProperty]
        public partial bool TextBoxEnabled { get; set; } = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsIdle), nameof(IsStarting), nameof(IsInProgress))]
        public partial MatchState State { get; set; }

        private int durationSaved = 10;

        public bool IsIdle => State == MatchState.Idle;
        public bool IsStarting => State == MatchState.Starting;
        public bool IsInProgress => State == MatchState.InProgress;

        private readonly IMatchController matchController;

        private IDisposable? dispatcherTimerDisposable;

        public MatchControlViewModel(IMatchController matchController)
        {
            this.matchController = matchController;
            matchController.PropertyChanged += onControllerPropertyChanged;
            State = matchController.MatchState;
        }

        private void onControllerPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(IMatchController.MatchState):
                    State = matchController.MatchState;
                    break;

                case nameof(IMatchController.MatchStartCountdown):
                    // in case countdown is reset, or that MatchState is changed just before the countdown
                    updateDuration();
                    break;
            }
        }

        partial void OnStateChanged(MatchState value)
        {
            switch (value)
            {
                case MatchState.Idle:
                    DurationText = durationSaved;
                    TextBoxEnabled = true;
                    dispatcherTimerDisposable?.Dispose();
                    break;

                case MatchState.Starting:
                    TextBoxEnabled = false;
                    dispatcherTimerDisposable?.Dispose();
                    updateDuration();
                    break;

                case MatchState.InProgress:
                    TextBoxEnabled = false;
                    dispatcherTimerDisposable?.Dispose();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }

        public async Task Click()
        {
            if (!ButtonEnabled) return;

            switch (State)
            {
                case MatchState.Idle:
                    await startMatch();
                    break;

                case MatchState.Starting:
                    await abortStartMatch();
                    break;

                case MatchState.InProgress:
                    await abortMatch();
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void updateDuration()
        {
            if (State != MatchState.Starting || matchController.MatchStartCountdown == null) return;

            dispatcherTimerDisposable?.Dispose();

            var currentTime = DateTimeOffset.UtcNow;
            var timeLeftSpan = matchController.MatchStartCountdown.EndsAt - currentTime;
            double timeLeftSeconds =  timeLeftSpan.TotalSeconds;
            double timeLeftSecondsFloor =  Math.Floor(timeLeftSeconds);
            int timeLeft = Math.Max(0, (int)timeLeftSecondsFloor);

            DurationText = timeLeft;
            if (timeLeft == 0) return;

            dispatcherTimerDisposable = DispatcherTimer.RunOnce(updateDuration, TimeSpan.FromSeconds(timeLeftSeconds - timeLeftSecondsFloor + 0.01));
        }

        private async Task startMatch()
        {
            try
            {
                ButtonEnabled = false;
                durationSaved = DurationText;
                await matchController.StartMatch(DurationText);
            }
            finally
            {
                ButtonEnabled = true;
            }
        }

        private async Task abortStartMatch()
        {
            try
            {
                ButtonEnabled = false;
                await matchController.StopMatchCountdown();
            }
            finally
            {
                ButtonEnabled = true;
            }
        }

        private async Task abortMatch()
        {
            try
            {
                ButtonEnabled = false;
                await matchController.AbortMatch();
            }
            finally
            {
                ButtonEnabled = true;
            }
        }

        public void Dispose()
        {
            matchController.PropertyChanged -= onControllerPropertyChanged;
            dispatcherTimerDisposable?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
