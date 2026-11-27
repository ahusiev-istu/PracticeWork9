using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeWork9
{
    internal class Scoreboard
    {
        public static void DisplaySession(object? sender, SessionEventArgs e)
        {
            Console.WriteLine(
                $"Табло: Група {e.Group} {e.Skaters} ковзанярів.");
        }
    }
}
