using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PracticeWork9
{
    internal class IceRink(string name, double maxTemperature)
    {
        public string Name => name;
        public double MaxTemp => maxTemperature;
        public double Temperature { get; private set; }
        public event EventHandler? IceSoftened;
        public event EventHandler<CancelEventArgs>? SessionStarting;
        public event EventHandler<SessionEventArgs>? SessionStarted;
        protected virtual void OnIceSoftened(EventArgs e) => IceSoftened?.Invoke(this, e);
        protected virtual void OnSessionStarting(CancelEventArgs e) => SessionStarting?.Invoke(this, e);
        protected virtual void OnSessionStarted(SessionEventArgs e) => SessionStarted?.Invoke(this, e);
        public int SessionStartedSubscribers => SessionStarted?.GetInvocationList().Length ?? 0;
        public void Measure(double temperature)
        {
            Temperature = temperature;
            Console.WriteLine($"{Name}:{Temperature: 0.0} °C");
            if (Temperature > MaxTemp)
{
                OnIceSoftened(EventArgs.Empty);
            }
        }
        public void StartSession(string group, int skaters)
        {
            Console.WriteLine($"\n{Name}: Підготовка до сеансу для групи {group}");
            CancelEventArgs e = new CancelEventArgs();
            OnSessionStarting(e);
            if (e.Cancel)
            {
                Console.WriteLine($"{Name}: Сеанс скасовано!");
                return;
            }
            Console.WriteLine($"{Name}: Сеанс розпочато!");
            OnSessionStarted(new SessionEventArgs(group, skaters));
        }



    }
}
