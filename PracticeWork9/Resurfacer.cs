using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PracticeWork9
{
    internal class Resurfacer
    {
        public bool Working { get; set; }
        public void CheckReadiness(object? sender, CancelEventArgs e)
        {
            if (Working)
            {
                Console.WriteLine("Resurfacer: Машина заливає лід. Початок сеансу неможливий!");
                e.Cancel = true;
            }
            else
            {
                Console.WriteLine("Resurfacer: Лід готовий до катання.");
            }
        }

    }
}
