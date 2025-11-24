using System.IO;
using System.Runtime.InteropServices;

namespace MathCore.Geometry3D
{
    [StructLayout(LayoutKind.Sequential)]
    public struct UVFace
    {
        /// <summary>
        /// First vertex index
        /// </summary>
        public int T0;
        /// <summary>
        /// Second vertex index
        /// </summary>
        public int T1;
        /// <summary>
        /// Third vertex index
        /// </summary>
        public int T2;
        public static UVFace ReadByBinary(BinaryReader b)
        {
            return new UVFace
            {
                T0 = b.ReadInt32(),
                T1 = b.ReadInt32(),
                T2 = b.ReadInt32()
            };
        }
    }
}
