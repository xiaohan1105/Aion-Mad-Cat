using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Numerics;
using System.Text;
using WorldInfoGenerator.FileFormats.Pak;

namespace WorldInfoGenerator.FileFormats
{
    public class H32Helper
    {
        public static Terrain GetTerrain(PakReader pakReader)
        {
            using (var br = new BinaryReader(new MemoryStream(pakReader.GetFile("terrain\\land_map.h32"))))
            {
                int width = (int)Math.Sqrt(br.BaseStream.Length / 3);
                List<Vector3> vertices = new List<Vector3>(width * width);
                bool isEmpty = true;
                int x = 0;
                int y = 0;
                while (br.BaseStream.Position < br.BaseStream.Length)
                {
                    int p1 = br.ReadUInt16();
                    byte mat = br.ReadByte();

                    // Detect terrains which have all zero heights, such as the abyss.
                    // AL allows a single nonzero value to set a constant height, but I don't believe any maps use this.
                    if (isEmpty && p1 != 0)
                        isEmpty = false;

                    float z = p1 / 32f;

                    vertices.Add(new Vector3(y * 2, x * 2, z));

                    if (++x == width)
                    {
                        x = 0;
                        y++;
                    }
                }
                return new Terrain(vertices, width, isEmpty);
            }
        }
        public static Terrain GetTerrainEmpty()
        {
            return new Terrain(new List<Vector3>(), 0, true);
        }
    }

    public class Terrain
    {
        public List<Vector3> Vertices { get; private set; }
        public int Width { get; private set; }
        public bool IsEmpty { get; private set; }
        public Terrain(IEnumerable<Vector3> vertices, int width, bool isEmpty)
        {
            Vertices = new List<Vector3>(vertices);
            Width = width;
            IsEmpty = isEmpty;
        }
    }
}
