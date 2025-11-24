using System;
using System.IO;
using System.Runtime.InteropServices;

namespace MathCore.Geometry3D
{
    [Serializable]
    public struct Face
    {
        /// <summary>
        /// First vertex index
        /// </summary>
        public int V0;
        /// <summary>
        /// Second vertex index
        /// </summary>
        public int V1;
        /// <summary>
        /// Third vertex index
        /// </summary>
        public int V2;
        public int Material;
        public int SmGroup;

        public Face(int v0, int v1, int v2) : this()
        {
            V0 = v0;
            V1 = v1;
            V2 = v2;
        }

        public static Face ReadByBinary(BinaryReader b)
        {
            return new Face
            {
                V0 = b.ReadInt32(),
                V1 = b.ReadInt32(),
                V2 = b.ReadInt32(),
                Material = b.ReadInt32(),
                SmGroup = b.ReadInt32()
            };
        }
    }
}
