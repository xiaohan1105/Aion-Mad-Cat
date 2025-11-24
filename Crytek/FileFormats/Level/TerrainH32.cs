using MathCore;
using System;
using System.Collections.Generic;
using System.IO;

namespace Crytek.FileFormats.Level
{
    public class TerrainH32
    {
        public List<Vector3F> vertices { get; private set; }
        public int width;
        public bool isEmpty = true;
        public int pos = 0;
        private HashSet<int> cutoutIndexes = new HashSet<int>();
        public TerrainH32(string path)
        {
            using (var fs = File.OpenRead(path))
            {
                Load(fs);
            }
        }

        public TerrainH32(Stream stream)
        {
            Load(stream);
        }
        private void Load(Stream stream)
        {
            using (var br = new BinaryReader(stream))
            {
                width = (int)Math.Sqrt(br.BaseStream.Length / 3);
                vertices = new List<Vector3F>(width * width);

                int x = 0;
                int y = 0;
                while (br.BaseStream.Position < br.BaseStream.Length)
                {
                    int p1 = br.ReadUInt16();
                    byte mat = br.ReadByte();
                    if (mat == 0x3F)
                    {
                        cutoutIndexes.Add((int)(br.BaseStream.Position / 3 - 1));
                    }

                    // Detect terrains which have all zero heights, such as the abyss.
                    // AL allows a single nonzero value to set a constant height, but I don't believe any maps use this.
                    if (isEmpty && p1 != 0)
                        isEmpty = false;

                    float z = p1 / 32f;

                    vertices.Add(new Vector3F(y * 2, x * 2, z));

                    if (++x == width)
                    {
                        x = 0;
                        y++;
                    }
                }
            }
        }
    }
}
