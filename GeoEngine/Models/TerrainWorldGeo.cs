using GeoEngineCore.Models.Geometry;
using MathCore.Bounding;
using MathCore.Bounding.Collison;
using System;
using System.IO;

namespace GeoEngineCore.Models
{
    public class TerrainWorldGeo : WorldGeo
    {
        public TerrainWorldGeo() : base(null)
        {

        }

        public override int CollideWith(ICollidable other, ref CollisionResults results,  bool singleSide = true, Func<BBNode, bool> validation = null)
        {
            return 0;
        }

        public override CollisionResults Collisions(float x1, float y1, float z1, float x2, float y2, float z2, float limit, bool changeDirection, bool fly, uint instanceId, params CollisionIntention[] collisions)
        {
            return new CollisionResults(collisions);
        }

        public override WorldGeo LoadGeoMap(string filePath)
        {
            if (!File.Exists(filePath)) return new DummyWorldGeo();
            using (var reader = new BinaryReader(File.OpenRead(filePath)))
            {
                WorldId = reader.ReadUInt32();
                Version = reader.ReadSingle();
                //if (Version != m_geoMeshs.Version) throw new Exception("Geo mesh version different!");
                short[] terrain;
                int size = 0;
                //Terrain
                if (reader.ReadByte() == 0)
                {
                    terrain = new short[1] { reader.ReadInt16() };
                }
                else
                {
                    size = reader.ReadInt32();
                    terrain = new short[size];
                    for (int i = 0; i < size; i++)
                    {
                        terrain[i] = reader.ReadInt16();
                    }
                }

                WorldSize = (ushort)MathF.Sqrt(size);
                Terrain = new Terrain((short)WorldSize, terrain);
                WorldSize *= 2;
            }
            return this;
        }
    }
}
