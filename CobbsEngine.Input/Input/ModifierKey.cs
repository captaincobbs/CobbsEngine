using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CobbsEngine.Input.Input
{
    public enum ModifierKey
    {
        None = 0,
        Shift = 2 << 0,
        Ctrl = 2 << 1,
        Alt = 2 << 2,
    }
}
