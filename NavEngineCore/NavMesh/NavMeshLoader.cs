using Common.Collections;
using MathCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace NavEngineCore.NavMesh
{
    [Serializable]
    public class NavMeshLoader
    {
        public Vector3F[] InputVerts;
        public int[] InputIndices;
        public List<byte[]> Tiles = new List<byte[]>();

        private const string Directory = @".\";

        public static NavMeshLoader Load(string fileName = "NavMeshData")
        {
            try
            {
                IFormatter formatter = new BinaryFormatter();
                Stream stream = new FileStream(GetPath(fileName), FileMode.Open, FileAccess.Read, FileShare.Read);
                NavMeshLoader data = (NavMeshLoader)formatter.Deserialize(stream);
                stream.Close();
                return data;
            }
            catch (Exception)
            {
                return new NavMeshLoader();
            }
        }
        public void SetTiles(IEnumerable<NavMeshTile> tiles)
        {
            Tiles.Clear();
            foreach (var tile in tiles)
            {
                Tiles.Add(tile.Data);
            }
        }
        private static string GetPath(string fileName)
        {
            EnsureDirectory();
            return Path.Combine(Directory, string.Format("{0}.nav", fileName));
        }
        private static void EnsureDirectory()
        {
            if (string.IsNullOrEmpty(Directory))
            {
                throw new Exception("Path is null");
            }

            if (!System.IO.Directory.Exists(Directory))
            {
                System.IO.Directory.CreateDirectory(Directory);
            }
        }

        public void Save(string fileName = "NavMeshData")
        {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(GetPath(fileName), FileMode.Create, FileAccess.Write, FileShare.None);
            formatter.Serialize(stream, this);
            stream.Close();
        }
        public void GetInputData(out Vector3F[] vertices, out int[] indices)
        {
            vertices = InputVerts.ToArray<Vector3F>();
            indices = InputIndices.ToArray<int>();
        }

        public void GetTileGeometry(NativeList<Vector3F> vertices, NativeList<int> indices)
        {
            NativeList<Vector3F> tileVerts = new NativeList<Vector3F>(2);
            NativeList<int> tileIndices = new NativeList<int>(2);
            foreach (byte[] data in Tiles)
            {
                NavMeshTile tile = new NavMeshTile();
                tile.Data = data;
                tile.GetTileVertices(tileVerts, tileIndices);

                // Copy vertices
                int vbase = vertices.Length;
                for (int i = 0; i < tileVerts.Length; i++)
                {
                    vertices.Add(tileVerts[i]);
                }

                // Copy indices with offset applied
                for (int i = 0; i < tileIndices.Length; i++)
                {
                    indices.Add(tileIndices[i] + vbase);
                }

                tileVerts.Clear();
                tileIndices.Clear();
            }

            tileVerts.Dispose();
            tileIndices.Dispose();
        }
    }
}
