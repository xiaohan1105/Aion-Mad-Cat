using MathCore;
using MathCore.Geometry3D;
using System;
using System.Runtime.InteropServices;

namespace GeoEngineCore.Models.Geometry
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public class Terrain
    {
        public short[] TerrainData;
        public short Width;
        public Terrain(short width, short[] terrain)
        {
            TerrainData = terrain;
            Width = width;
        }
        public Vector3F VertexLookup(int x, int y)
        {
            if (x * Width + y >= TerrainData.Length) return Vector3F.Zero;
            return new Vector3F(x * 2, y * 2, TerrainData[x * Width + y]);
        }
        public virtual float TerraionCollision(float x, float y, Ray3F ray, out Triangle3F triangle)
        {
            triangle = default;
            int xInt = (int)(x / 2f);
            int yInt = (int)(y / 2f);
            // p1-----p2
            // || ||
            // || ||
            // p3-----p4
            float p1, p2, p3, p4;
            if (TerrainData.Length == 1)
            {
                p1 = p2 = p3 = p4 = TerrainData[0];
            }
            else
            {
                if (xInt < 0 || yInt < 0) return float.NaN;
                p1 = VertexLookup(xInt, yInt).Z;
                p2 = VertexLookup(xInt + 1, yInt).Z;
                p3 = VertexLookup(xInt, yInt + 1).Z;
                p4 = VertexLookup(xInt + 1, yInt + 1).Z;
            }

            Vector3F result;
            if (p1 >= 0 && p2 >= 0 && p3 >= 0)
            {
                triangle = new Triangle3F(VertexLookup(xInt, yInt), VertexLookup(xInt + 1, yInt), VertexLookup(xInt, yInt + 1));
                if (IntersectMethods.Intersect(ray, triangle, out result, false))
                {
                    return result.Z;
                }
            }
            if (p4 >= 0 && p2 >= 0 && p3 >= 0)
            {
                triangle = new Triangle3F(VertexLookup(xInt + 1, yInt + 1), VertexLookup(xInt + 1, yInt), VertexLookup(xInt, yInt + 1));
                if (IntersectMethods.Intersect(ray, triangle, out result, false))
                {
                    return result.Z;
                }
            }
            return float.NaN;
        }
    }
}
