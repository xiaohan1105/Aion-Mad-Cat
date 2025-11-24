using System;
using System.IO;
using System.Runtime.InteropServices;

namespace MathCore.Geometry3D
{
    /// <summary>
    /// Vertex with position p(Vector3) and normal n(Vector3)
    /// </summary>
    [Serializable]
    public struct Vertex
    {
        public Vector3F Position;
        public Vector3F Normal;
        public static Vertex ReadByBinary(BinaryReader b)
        {
            return new Vertex
            {
                Position = Vector3F.Read(b),
                Normal = Vector3F.Read(b)
            };
        }
    }
}
