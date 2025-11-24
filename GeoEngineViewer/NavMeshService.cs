using HelixToolkit.Wpf;
using MathCore;
using NavEngineCore;
using NavEngineCore.Collections;
using NavEngineCore.Detour;
using NavEngineCore.NavMesh;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace GeoEngineViewer
{
    public sealed class NavMeshService
    {
        private static NavMeshService instance = null;
        private static readonly object padlock = new object();
        public static NavMeshService Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new NavMeshService();
                    }
                    return instance;
                }
            }
        }
        public NavMeshBuilder Builder;
        private NavMeshLoader NavMeshLoader;
        private uint m_worldId;
        public bool LoadedNavMesh => NavMeshLoader.Tiles.Count > 0;
        public void LoadMap(uint worldId)
        {
            m_worldId = worldId;
            NavMeshLoader = NavMeshLoader.Load(m_worldId.ToString());
        }
        public void SaveNavMesh()
        {
            if(Builder != null)
            {
                NavMeshLoader.Save(m_worldId.ToString());
            }
        }
        public void GenerateNavMesh()
        {
            NavMeshBuildSettings buildSettings = NavMeshBuildSettings.Default();
            NavAgentSettings agentSettings = NavAgentSettings.Default();
            Builder = new NavMeshBuilder(buildSettings, agentSettings);
            NavMeshInputBuilder input = new NavMeshInputBuilder(default);
            List<Vector3F> points;
            List<int> indices;
            List<byte> areas;
            GeoMeshService.Instance.AllInOneTri(out points, out indices, out areas);
            input.Append(points.ToArray(), indices.ToArray(), areas.ToArray());
            Builder.BuildAllFromSingleInput(input.ToBuildInput());
            NavMeshLoader.SetTiles(Builder.Tiles.Values);
        }
        public MeshGeometryVisual3D GetNavMeshModel(int tableSize)
        {
            MeshGeometry3D NavigationGraphModel = new MeshGeometry3D();
            float halfSize = tableSize / 2f;
            AiNativeList<Vector3F> vertices = new AiNativeList<Vector3F>(2);
            AiNativeList<int> indices = new AiNativeList<int>(2);
            NavMeshLoader.GetTileGeometry(vertices, indices);
            for (int i = 0; i < vertices.Length; i++)
            {
                NavigationGraphModel.Positions.Add(new Point3D(vertices[i].X - halfSize, -vertices[i].Z - halfSize, vertices[i].Y));
            }
            for (int i = 0; i < indices.Length; i++)
            {
                NavigationGraphModel.TriangleIndices.Add(indices[i]);
            }

            vertices.Dispose();
            indices.Dispose();

            return new MeshGeometryVisual3D()
            {
                MeshGeometry = NavigationGraphModel,
                Material = MaterialHelper.CreateMaterial(Colors.Purple),
                BackMaterial = MaterialHelper.CreateMaterial(Colors.Gray)
            };
        }
    }
}
