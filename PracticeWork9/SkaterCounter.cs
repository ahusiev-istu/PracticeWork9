using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeWork9
{
    internal class SkaterCounter
    {
        public int TotalSkaters { get; private set; }
        public void CountSkaters(object? sender, SessionEventArgs e)
        {
            TotalSkaters += e.Skaters;

            Console.WriteLine(
                $"SkaterCounter: Група {e.Group}, ковзанярів: {e.Skaters}. " +
                $"Загалом: {TotalSkaters}");
        }
    }
}
