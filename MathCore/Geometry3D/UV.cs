using System.IO;
using System.Runtime.InteropServices;

namespace MathCore.Geometry3D
{
    [StructLayout(LayoutKind.Sequential)]
    public struct UV
    {
        public float U;
        public float V;
        public static UV ReadByBinary(BinaryReader b)
        {
            return new UV
            {
                U = b.ReadSingle(),
                V = b.ReadSingle()
            };
        }
    }
}
