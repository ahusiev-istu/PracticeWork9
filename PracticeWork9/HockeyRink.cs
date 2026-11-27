using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;

namespace PracticeWork9
{
    internal class HockeyRink(string name, int capacity, int playersCount) : IceRink(name, capacity)
    {
        public int PlayersCount = playersCount;
        protected override void OnSessionStarted(SessionEventArgs e)
        {
            int teams = e.Skaters / PlayersCount;

            Console.WriteLine(
                $"HockeyRink: З групи {e.Group} можна скласти {teams} повних команд.");

            base.OnSessionStarted(e);
        }
    }
}
