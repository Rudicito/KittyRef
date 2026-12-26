using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Desktop.Room.Interfaces;

namespace KittyRef.Desktop.ViewModels.Components
{
    public partial class TimerControlViewModel : ObservableObject, IDisposable
    {
        private readonly ITimerController timerController;

        private IDisposable? dispatcherTimerDisposable;

        private int durationSaved = 90;

        [ObservableProperty]
        public partial int DurationText { get; set; } = 90;

        [ObservableProperty]
        public partial bool ButtonEnabled { get; set; } = true;

        [ObservableProperty]
        public partial bool TextBoxEnabled { get; set; } = true;

        [ObservableProperty]
        public partial string ReasonText { get; set; } = string.Empty;

        public bool IsIdle => timerController.TimerCountdown == null;
        public bool IsRunning => timerController.TimerCountdown != null;

        public TimerControlViewModel(ITimerController timerController)
        {
            this.timerController = timerController;
            timerController.PropertyChanged += timerControllerOnPropertyChanged;
            applyTimerState();
        }

        private void timerControllerOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(timerController.TimerCountdown):
                    applyTimerState();
                    break;
            }
        }

        private void applyTimerState()
        {
            OnPropertyChanged(nameof(IsIdle));
            OnPropertyChanged(nameof(IsRunning));
            TextBoxEnabled = IsIdle;

            dispatcherTimerDisposable?.Dispose();

            if (IsRunning) updateDuration();
            else DurationText = durationSaved;
        }

        public async Task Click()
        {
            if (!ButtonEnabled) return;

            if (IsIdle)
            {
                await startTimer();
            }
            else
            {
                await abortTimer();
            }
        }

        private async Task startTimer()
        {
            try
            {
                ButtonEnabled = false;
                durationSaved = DurationText;
                await timerController.StartTimer(DurationText, ReasonText == string.Empty ? null : ReasonText);
            }
            finally
            {
                ButtonEnabled = true;
            }
        }

        private async Task abortTimer()
        {
            try
            {
                ButtonEnabled = false;
                await timerController.StopTimer();
            }
            finally
            {
                ButtonEnabled = true;
            }
        }

        private void updateDuration()
        {
            if (timerController.TimerCountdown == null) return;

            dispatcherTimerDisposable?.Dispose();

            var currentTime = DateTimeOffset.UtcNow;
            var timeLeftSpan = timerController.TimerCountdown.EndsAt - currentTime;
            double timeLeftSeconds =  timeLeftSpan.TotalSeconds;
            double timeLeftSecondsFloor =  Math.Floor(timeLeftSeconds);
            int timeLeft = Math.Max(0, (int)timeLeftSecondsFloor);

            DurationText = timeLeft;
            if (timeLeft == 0) return;

            dispatcherTimerDisposable = DispatcherTimer.RunOnce(updateDuration, TimeSpan.FromSeconds(timeLeftSeconds - timeLeftSecondsFloor + 0.01));
        }

        public void Dispose()
        {
            timerController.PropertyChanged -= timerControllerOnPropertyChanged;
            dispatcherTimerDisposable?.Dispose();
        }
    }
}
