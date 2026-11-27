using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeWork9
{
    internal class SessionEventArgs : EventArgs
    {
        public string Group { get; }
        public int Skaters { get; }
        public SessionEventArgs(string group, int skaters)
        {
            Group = group;
            Skaters = skaters;
        }
    }
}
