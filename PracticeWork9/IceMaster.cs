using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeWork9
{
    internal class IceMaster
    {
        public void HandleSoftIce(object? sender, EventArgs e)
        {
            if (sender is IceRink rink)
            {
                Console.WriteLine(
                    $"IceMaster: На ковзанці {rink.Name} лід розм'якшився! " +
                    $"Допустима температура: {rink.MaxTemp} °C");
            }
        }
    }
}
