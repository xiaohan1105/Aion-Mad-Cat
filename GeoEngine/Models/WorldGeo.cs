using GeoEngineCore.Models.Geometry;
using MathCore;
using MathCore.Bounding;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using MathCore.Geometry3D.Bounding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GeoEngineCore.Models
{
    [Serializable]
    public class WorldGeo
    {
        #region Variables
        protected GeoMeshs m_geoMeshs;
        protected List<MapGeoObject> m_mapGeoObjects;
        protected BBTree m_bBTree;
        #endregion
        public ushort WorldSize { get; protected set; }
        public uint WorldId { get; protected set; }
        public float Version { get; protected set; }
        public int TerrainMapSize => Terrain.TerrainData.Length;
        public Terrain Terrain { get; protected set; }
        public List<MapGeoObject> MapGeoObjects => m_mapGeoObjects;
        public BBTree BBTree => m_bBTree;
        public WorldGeo(GeoMeshs geoMeshs)
        {
            m_geoMeshs = geoMeshs;
            m_mapGeoObjects = new List<MapGeoObject>();
            m_bBTree = new BBTree();
        }
        public virtual int CollideWith(ICollidable other, ref CollisionResults results, bool singleSide = true, Func<BBNode, bool> validation = null)
        {
            int total = 0;

            total += m_bBTree.CollideWith(other, ref results, singleSide, validation);

            return total;
        }
        public virtual float GetZ(float x, float y, float z = -1, float surfaceZ = -1, uint instanceId = 1)
        {
            Vector3F pos = new Vector3F(x, y, z == -1 ? 4000f : z + 1f);
            Vector3F dir = new Vector3F(x, y, z - 100f);

            Ray3F ray = new Ray3F(pos, dir, (dir - pos).Length);

            CollisionResults results = new CollisionResults(CollisionIntention.Physical | CollisionIntention.Walk);

            CollideWith(ray, ref results, false);

            float height = Terrain.TerraionCollision(x, y, ray, out _);

            if (!float.IsNaN(height) && height > 0 && (z == -1 || height < z + 1f))
            {
                Vector3F contact = new Vector3F(x, y, height);
                float distance = z != -1 ? Math.Abs(z - height + 1f) : (contact - pos).Length;
                results.AddCollison(new CollisionResult(contact, distance));
            }
            if (results.Count == 0) return z;
            return results.ClosestCollision.ContactPoint.Z;
        }
        public virtual CollisionResults Collisions(float x, float y, float z, float targetX, float targetY, float targetZ, float limit, bool changeDirection, bool fly, uint instanceId, params CollisionIntention[] collisions)
        {
            if (!fly && changeDirection)
            {
                z = GetZ(x, y, z, -1, instanceId);
            }
            z += 1f;
            targetZ += 1f;
            Vector3F start = new Vector3F(x, y, z);
            Vector3F end = new Vector3F(targetX, targetY, targetZ);
            Vector3F pos = new Vector3F(x, y, z);
            Vector3F dir = new Vector3F(targetX, targetY, targetZ);

            CollisionResults results = new CollisionResults(collisions);

            Ray3F r = new Ray3F(dir, pos, limit != 0 ? limit : (dir - pos).Length);
            Vector3F terrain = CalculateTerrainCollision(start.X, start.Y, start.Z, end.X, end.Y, end.Z, r);
            if (terrain != default)
            {
                results.AddCollison(new CollisionResult(terrain, (terrain - pos).Length));
            }

            CollideWith(r, ref results);
            return results;
        }
        public bool CanSee(float x, float y, float z, float targetX, float targetY, float targetZ, float limit, bool changeDirection, bool fly, uint instanceId)
        {
            targetZ += 1;
            z += 1;
            float x2 = x - targetX;
            float y2 = y - targetY;
            float distance = MathF.Sqrt(x2 * x2 + y2 * y2);
            if (distance > 80f)
            {
                return false;
            }
            int intD = (int)Math.Abs(distance);

            Vector3F pos = new Vector3F(x, y, z);
            Vector3F dir = new Vector3F(targetX, targetY, targetZ);

            Ray3F r = new Ray3F(pos, dir, limit != 0 ? limit : (dir - pos).Length);
            for (float s = 2; s < intD; s += 2)
            {
                float tempX = targetX + x2 * s / distance;
                float tempY = targetY + y2 * s / distance;
                float tempZ = Terrain.TerraionCollision(tempX, tempY, r, out _);
                if (!float.IsNaN(tempZ))
                {
                    return false;
                }
            }
            CollisionResults results = new CollisionResults(CollisionIntention.Physical | CollisionIntention.Door);
            int collisions = CollideWith(r, ref results);
            return results.Count == 0 && collisions == 0;
        }
        public Vector3F CalculateTerrainCollision(float x1, float y1, float z1, float targetX, float targetY, float targetZ, Ray3F r)
        {
            return CalculateTerrainCollision(x1, y1, z1, targetX, targetY, targetZ, r, out _);
        }
        public Vector3F CalculateTerrainCollision(float x1, float y1, float z1, float targetX, float targetY, float targetZ, Ray3F r, out Triangle3F triangle)
        {
            triangle = default;
            float x2 = targetX - x1;
            float y2 = targetY - y1;
            int intD = (int)Math.Abs(r.Limit);

            for (float s = 0; s < intD; s += 2)
            {
                float tempX = x1 + x2 * s / r.Limit;
                float tempY = y1 + y2 * s / r.Limit;
                float z = Terrain.TerraionCollision(tempX, tempY, r, out triangle);
                if (!float.IsNaN(z))
                {
                    return new Vector3F(tempX, tempY, z);
                }
            }
            return default;
        }
        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="z1"></param>
        /// <param name="targetX"></param>
        /// <param name="targetY"></param>
        /// <param name="targetZ"></param>
        /// <param name="r"></param>
        /// <param name="range"></param>
        /// <param name="triangles"></param>
        /// <returns></returns>
        public ICollection<Vector3F> CalculateTerrainCollisionRange(float x1, float y1, float z1, float targetX, float targetY, float targetZ, Ray3F r, int range, out ICollection<Triangle3F> triangles)
        {
            triangles = default;
            float x2 = targetX - x1;
            float y2 = targetY - y1;
            int intD = (int)Math.Abs(r.Limit);

            var resultsZ = new List<Vector3F>();
            Triangle3F triangle;
            for (float s = 0; s < intD; s += 2)
            {
                float tempX = x1 + x2 * s / r.Limit;
                float tempY = y1 + y2 * s / r.Limit;
                float z = Terrain.TerraionCollision(tempX, tempY, r, out triangle);
                if (!float.IsNaN(z))
                {
                    resultsZ.Add(new Vector3F(tempX, tempY, z));
                    triangles.Add(triangle);
                    for (int i = 1; i <= range; i++)
                    {
                        for (int j = 0; j < range; j++)
                        {
                            
                        }
                    }
                }
            }
            return resultsZ;
        }

        public virtual WorldGeo LoadGeoMap(string filePath)
        {
            if (!File.Exists(filePath)) return new DummyWorldGeo();
            using (var reader = new BinaryReader(File.OpenRead(filePath)))
            {
                WorldId = reader.ReadUInt32();
                Version = reader.ReadSingle();
                if (Version != m_geoMeshs.Version) throw new Exception("Geo mesh version different!");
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
                    //
                }

                WorldSize = (ushort)MathF.Sqrt(size);
                Terrain = new Terrain((short)WorldSize, terrain);
                WorldSize *= 2;

                m_bBTree.SetRootBox(new BoundingBox3F(new Vector3F(0, 0, 0), new Vector3F(WorldSize, WorldSize, WorldSize)));

                string name;
                Matrix4F matrix;
                ushort eventType;
                int index = 0;
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    name = Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadUInt16()));

                    matrix = new Matrix4F();

                    matrix.M11 = reader.ReadSingle();
                    matrix.M21 = reader.ReadSingle();
                    matrix.M31 = reader.ReadSingle();

                    matrix.M12 = reader.ReadSingle();
                    matrix.M22 = reader.ReadSingle();
                    matrix.M32 = reader.ReadSingle();

                    matrix.M13 = reader.ReadSingle();
                    matrix.M23 = reader.ReadSingle();
                    matrix.M33 = reader.ReadSingle();

                    matrix.M14 = reader.ReadSingle();
                    matrix.M24 = reader.ReadSingle();
                    matrix.M34 = reader.ReadSingle();

                    matrix.M44 = 1f;

                    eventType = reader.ReadUInt16();
                    if (m_geoMeshs.Models.ContainsKey(name))
                    {
                        AddObject(new MapGeoObject(++index, name, matrix, eventType), m_geoMeshs.Models[name]);
                    }
                }
            }
            m_bBTree.BuildTree();
            return this;
        }
        protected void AddObject(MapGeoObject mapObject, GeometryModel node)
        {
            foreach (var mesh in node.GeometryMeshs)
            {
                m_bBTree.Insert(mapObject.Id, mesh, mapObject.Matrix, mapObject.EventType);
            }
            m_mapGeoObjects.Add(mapObject);
        }
    }
}
