using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeWork9
{
    internal class CoachApp : IDisposable
    {
        private IceRink rink;

        public CoachApp(IceRink rink)
        {
            this.rink = rink;
            rink.SessionStarted += NotifyCoach;

            Console.WriteLine("CoachApp: Підписано на подію.");
        }

        private void NotifyCoach(object? sender, SessionEventArgs e)
        {
            Console.WriteLine(
                $"CoachApp: Повідомлення тренеру! " +
                $"Група {e.Group}, ковзанярів: {e.Skaters}");
        }

        public void Dispose()
        {
            rink.SessionStarted -= NotifyCoach;
            Console.WriteLine("CoachApp: Відписано від події.");
        }
    }
}
