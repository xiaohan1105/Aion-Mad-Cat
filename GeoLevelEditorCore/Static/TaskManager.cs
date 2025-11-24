using GeoEngineCore.Models;
using GeoLevelEditorCore.Models.Enums;
using MathCore;
using MathCore.Bounding.Collison;
using Microsoft.Xna.Framework;
using NavEngineCore;
using NavEngineCore.Detour;
using NavEngineCore.NavMesh;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static MathCore.Bounding.BBTree;

namespace GeoLevelEditorCore.Static
{
    public delegate void SavedGeoMapDelegate();
    public delegate void GeneratedNavmeshDelegate();
    public class TaskManager
    {
        public static SavedGeoMapDelegate SavedGeoMapDelegate;
        public static GeneratedNavmeshDelegate GeneratedNavmeshDelegate;

        private static TaskManager instance = null;
        private static readonly object padlock = new object();
        public static TaskManager Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new TaskManager();
                    }
                    return instance;
                }
            }
        }
        public void SaveMapGeo(out Task loadTaskOut, out CancellationTokenSource cancellation)
        {
            cancellation = new CancellationTokenSource();
            CancellationToken ct = cancellation.Token;
            loadTaskOut = Task.Factory.StartNew(() =>
            {
                if (ViewerStats.GeoMap != null)
                {
                    ViewerStats.GeoMeshs.SaveMeshs(ViewerStats.GeoMap.BBTree, ct);
                    ViewerStats.GeoMap.SaveGeoMap(ct);
                }
                if (ViewerStats.NavMeshLoader != null)
                {
                    ViewerStats.NavMeshLoader.Save(ViewerStats.GeoMap.WorldId.ToString());
                }
                SavedGeoMapDelegate?.Invoke();
            }, cancellation.Token);
        }
        public void GenerateNavmesh(out Task loadTaskOut, out CancellationTokenSource cancellation)
        {
            cancellation = new CancellationTokenSource();
            CancellationToken ct = cancellation.Token;
            loadTaskOut = Task.Factory.StartNew(() =>
            {
                NavMeshBuilder Builder = new NavMeshBuilder(ViewerStats.BuildSettings, ViewerStats.AgentSettings);
                NavMeshInputBuilder input = new NavMeshInputBuilder(default);

                List<Vector3F> points = new List<Vector3F>();
                List<int> indices = new List<int>();
                List<byte> areas = new List<byte>();

                var vertices = ViewerStats.LevelViewer.ScreenManager.MainLogic.TerrainComponent.GetSelectedVertices();

                for (int i = 0; i < vertices.Count; i += 6)
                {
                    indices.Add(points.Count);
                    var pos = vertices[i].Position;
                    points.Add(new Vector3F(pos.X, pos.Z, -pos.Y));

                    indices.Add(points.Count);
                    pos = vertices[i + 5].Position;
                    points.Add(new Vector3F(pos.X, pos.Z, -pos.Y));
                    indices.Add(points.Count);

                    pos = vertices[i + 1].Position;
                    points.Add(new Vector3F(pos.X, pos.Z, -pos.Y));

                    areas.Add(DtArea.WALKABLE);

                    indices.Add(points.Count);
                    pos = vertices[i].Position;
                    points.Add(new Vector3F(pos.X, pos.Z, -pos.Y));

                    indices.Add(points.Count);
                    pos = vertices[i + 2].Position;
                    points.Add(new Vector3F(pos.X, pos.Z, -pos.Y));
                    indices.Add(points.Count);

                    pos = vertices[i + 5].Position;
                    points.Add(new Vector3F(pos.X, pos.Z, -pos.Y));

                    areas.Add(DtArea.WALKABLE);
                }

                //int width = ViewerStats.GeoMap.WorldSize / 2;
                //for (int y = 0; y < width - 1; y++)
                //{
                //    for (int x = 0; x < width - 1; x++)
                //    {
                //        var vp1 = ViewerStats.GeoMap.Terrain.VertexLookup(x, y);
                //        var vp2 = ViewerStats.GeoMap.Terrain.VertexLookup(x, y + 1);
                //        var vp3 = ViewerStats.GeoMap.Terrain.VertexLookup(x + 1, y);
                //        var vp4 = ViewerStats.GeoMap.Terrain.VertexLookup(x + 1, y + 1);
                //        // Tri 1/2
                //        indices.Add(points.Count);
                //        points.Add(vp1);
                //        indices.Add(points.Count);
                //        points.Add(vp2);
                //        indices.Add(points.Count);
                //        points.Add(vp3);
                //        areas.Add(DtArea.WALKABLE);

                //        // Tri 2/2
                //        indices.Add(points.Count);
                //        points.Add(vp3);
                //        indices.Add(points.Count);
                //        points.Add(vp2);
                //        indices.Add(points.Count);
                //        points.Add(vp4);
                //        areas.Add(DtArea.WALKABLE);
                //    }
                //}
                //int tableSize = ViewerStats.GeoMap.WorldSize;
                //for (int y = 0; y < tableSize; y++)
                //{
                //    for (var x = 0; x < tableSize; x++)
                //    {
                //        points2.Add(new Vector3F(x, ViewerStats.GeoMap.Terrain.VertexLookup(x, y).Z, -y));
                //    }
                //}

                //defining triangles
                //int ind1 = 0;
                //int ind2 = 0;
                //int xLenght = tableSize;
                //for (var y = 0; y < tableSize - 1; y++)
                //{
                //    for (var x = 0; x < tableSize - 1; x++)
                //    {
                //        ind1 = x + y * xLenght;
                //        ind2 = ind1 + xLenght;

                //        //first triangle
                //        indices2.Add(ind1); indices2.Add(ind2 + 1); indices2.Add(ind2);
                //        areas2.Add(DtArea.WALKABLE);
                //        //second triangle
                //        indices2.Add(ind1); indices2.Add(ind1 + 1); indices2.Add(ind2 + 1);
                //        areas2.Add(DtArea.WALKABLE);
                //    }
                //}
                ViewerStats.GeoMap.GeoBBTree.TraverseMesh((node) =>
                {
                    if ((node.NodeAction & NodeAction.MeshDelete) == NodeAction.MeshDelete || (node.NodeAction & NodeAction.NodeDelete) == NodeAction.NodeDelete || !node.IsWalkable) return;
                    foreach (var face in node.GeometryMesh.Mesh.Faces)
                    {
                        indices.Add(points.Count + face.V0); indices.Add(points.Count + face.V1); indices.Add(points.Count + face.V2);
                        areas.Add((node.Intentions & CollisionIntention.Walk) == CollisionIntention.Walk ? DtArea.WALKABLE : DtArea.NULL);
                    }
                    foreach (var point in node.GeometryMesh.Mesh.Points)
                    {
                        Vector3F tpoint = node.Transformer.Transform(point);
                        points.Add(new Vector3F(tpoint.X, tpoint.Z, -tpoint.Y));
                    }
                });
                input.Append(points.ToArray(), indices.ToArray(), areas.ToArray());
                Builder.BuildAllFromSingleInput(input.ToBuildInput(), ct);

                ViewerStats.NavMeshLoader = new NavMeshLoader();

                ViewerStats.NavMeshLoader.SetTiles(Builder.Tiles.Values);

                AiNavMesh navmesh = new AiNavMesh(ViewerStats.BuildSettings.TileSize, ViewerStats.BuildSettings.CellSize);
                navmesh.AddOrReplaceTiles(ViewerStats.NavMeshLoader.Tiles);
                ViewerStats.NavMesh = navmesh;
                GeneratedNavmeshDelegate?.Invoke();

            }, cancellation.Token);
        }
    }
}
