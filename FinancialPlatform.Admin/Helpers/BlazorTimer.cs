////https://stackoverflow.com/questions/67945593/how-i-can-create-a-timer-component-in-blazor-and-start-it-from-outside-of-compon

using System.Timers;
using Timer = System.Timers.Timer;

namespace FinancialPlatform.Admin.Helpers
{
    public class BlazorTimer
    {
        private Timer _timer;
        private int count;
        private int end;
        internal void SetTimer(double interval, int start, int _end)
        {
            _timer = new Timer(interval);
            _timer.Elapsed += Counter;
            _timer.Enabled = true;
            count = start;
            end = _end;
            _timer.Start();
        }

        private void Counter(object sender, ElapsedEventArgs e)
        {
            count++;
            if (count >= end)
            {
                ((Timer)sender).Stop();
                TimerEventArgs args = new TimerEventArgs { Count = count };
                OnCountCompleted(args);
            }
        }


        protected virtual void OnCountCompleted(TimerEventArgs args)
        {
            EventHandler<TimerEventArgs> handler = CountCompleted;
            if (handler != null)
            {
                handler(this, args);
            }
        }

        public event EventHandler<TimerEventArgs> CountCompleted;
    }

    public class TimerEventArgs : EventArgs
    {
        public int Count { get; set; }
    }
}
