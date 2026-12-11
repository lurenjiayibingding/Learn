using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CoreConsoleThread.Types
{
    public class CacheLine
    {
        public static void Run()
        {

        }
    }

    [StructLayout(LayoutKind.Explicit)]
    public class Data
    {
        [FieldOffset(0)]
        public int field1;

        [FieldOffset(64)]
        public int field2;
    }
}
