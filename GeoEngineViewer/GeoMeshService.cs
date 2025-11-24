using GeoEngineCore.Models;
using HelixToolkit.Wpf;
using MathCore;
using MathCore.Bounding;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using NavEngineCore.Detour;
using NavEngineCore.NavMesh;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace GeoEngineViewer
{
    public sealed class GeoMeshService
    {
        public WorldGeo GeoMap { get; private set; }
        public bool LoadedGeoMap { get { return GeoMap != null; } }
        private static GeoMeshService instance = null;
        private static readonly object padlock = new object();

        public static GeoMeshService Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new GeoMeshService();
                    }
                    return instance;
                }
            }
        }
        public int TerrainMapSize => GeoMap.TerrainMapSize;
        public void LoadMap(uint worldId)
        {
            GeoMap = new WorldGeo(null);
        }
        public List<NavMeshBuildInput> GetNavMeshInputs()
        {
            List<NavMeshBuildInput> inputs = new List<NavMeshBuildInput>();
            List<Vector3F> points = new List<Vector3F>();
            List<int> tris = new List<int>();
            ushort minX = 0, minY = 0, maxX = GeoMap.WorldSize, maxY = GeoMap.WorldSize;
            int tableSize = GeoMap.WorldSize;
            float halfSize = tableSize / 2f;

            //adding point
            for (var y = minY; y < maxY; y++)
            {
                for (var x = minX; x < maxX; x++)
                {
                    points.Add(new Vector3F(x, GeoMap.Terrain.VertexLookup(x, y).Z, -y));
                }
            }

            //defining triangles
            int ind1 = 0;
            int ind2 = 0;
            int xLenght = tableSize;
            for (var y = 0; y < tableSize - 1; y++)
            {
                for (var x = 0; x < tableSize - 1; x++)
                {
                    ind1 = x + y * xLenght;
                    ind2 = ind1 + xLenght;

                    //first triangle
                    tris.Add(ind1); tris.Add(ind2 + 1); tris.Add(ind2);
                    //second triangle
                    tris.Add(ind1); tris.Add(ind1 + 1); tris.Add(ind2 + 1);
                }
            }
            NavMeshInputBuilder input = new NavMeshInputBuilder(default);
            input.Append(points.ToArray(), tris.ToArray(), DtArea.WALKABLE);
            inputs.Add(input.ToBuildInput());

            GetTreeNode(GeoMap.BBTree.Root, ref inputs);

            return inputs;
        }

        internal MeshGeometryVisual3D AllInOneGeometryModel()
        {
            List<int> tris = new List<int>();
            List<Vector3F> points = new List<Vector3F>();
            AllInOneTri(out points, out tris, out _);
            MeshGeometry3D mesh = new MeshGeometry3D();
            int tableSize = GeoMap.WorldSize;
            float halfSize = tableSize / 2f;
            foreach (var point in points)
            {
                mesh.Positions.Add(new Point3D(point.X - halfSize, -point.Z - halfSize, point.Y));
            }
            foreach (var tri in tris)
            {
                mesh.TriangleIndices.Add(tri);
            }
            return new MeshGeometryVisual3D()
            {
                MeshGeometry = mesh,
                Material = MaterialHelper.CreateMaterial(Colors.Green),
                BackMaterial = MaterialHelper.CreateMaterial(Colors.Gray)
            };
        }

        void GetTreeNode(BBNode node, ref List<NavMeshBuildInput> inputs)
        {
            foreach (var child in node.Children)
            {
                if (child.GeometryMesh != null)
                {
                    List<int> tris = new List<int>();
                    List<Vector3F> points = new List<Vector3F>();
                    Vector3F tCenter = child.Transformer.Transform(child.GeometryMesh.Center);
                    if (ZoneMeshService.Instance.IsInZone(tCenter))
                    {
                        foreach (var face in child.GeometryMesh.Mesh.FacesPtr)
                        {
                            tris.Add(face.V0);
                            tris.Add(face.V1);
                            tris.Add(face.V2);
                        }
                        foreach (var point in child.GeometryMesh.Mesh.Points.Points)
                        {
                            Vector3F tpoint = child.Transformer.Transform(point);
                            points.Add(new Vector3F(tpoint.X, tpoint.Z, -tpoint.Y));
                        }
                        NavMeshInputBuilder input = new NavMeshInputBuilder(default);
                        input.Append(points.ToArray(), tris.ToArray(), DtArea.WALKABLE);
                        inputs.Add(input.ToBuildInput());
                    }
                }
                else
                {
                    GetTreeNode(child, ref inputs);
                }
            }
        }
        public void AllInOneTri(out List<Vector3F> points, out List<int> tris, out List<byte> areas)
        {
            points = new List<Vector3F>();
            tris = new List<int>();
            areas = new List<byte>();
            ushort minX = 0, minY = 0, maxX = GeoMap.WorldSize, maxY = GeoMap.WorldSize;
            int tableSize = GeoMap.WorldSize;
            float halfSize = tableSize / 2f;

            //adding point
            for (var y = minY; y < maxY; y++)
            {
                for (var x = minX; x < maxX; x++)
                {
                    points.Add(new Vector3F(x, GeoMap.Terrain.TerrainData[x / 2, y / 2], -y));
                }
            }

            //defining triangles
            int ind1 = 0;
            int ind2 = 0;
            int xLenght = tableSize;
            for (var y = 0; y < tableSize - 1; y++)
            {
                for (var x = 0; x < tableSize - 1; x++)
                {
                    ind1 = x + y * xLenght;
                    ind2 = ind1 + xLenght;

                    //first triangle
                    tris.Add(ind1); tris.Add(ind2 + 1); tris.Add(ind2);
                    areas.Add(DtArea.WALKABLE);
                    //second triangle
                    tris.Add(ind1); tris.Add(ind1 + 1); tris.Add(ind2 + 1);
                    areas.Add(DtArea.WALKABLE);
                }
            }
            GetTreeNode(GeoMap.BBTree.Root, ref points, ref tris, ref areas);
        }
        public IEnumerable<Triangle3F> AllInOneTri()
        {
            List<Triangle3F> result = new List<Triangle3F>();
            List<Vector3F> points = new List<Vector3F>();
            ushort minX = 0, minY = 0, maxX = GeoMap.WorldSize, maxY = GeoMap.WorldSize;
            int tableSize = GeoMap.WorldSize;
            float halfSize = tableSize / 2f;

            //adding point
            for (var y = minY; y < maxY; y++)
            {
                for (var x = minX; x < maxX; x++)
                {
                    points.Add(new Vector3F(x, GeoMap.Terrain.TerrainData[x / 2, y / 2], -y));
                }
            }

            //defining triangles
            int ind1 = 0;
            int ind2 = 0;
            int xLenght = tableSize;
            for (var y = 0; y < tableSize - 1; y++)
            {
                for (var x = 0; x < tableSize - 1; x++)
                {
                    ind1 = x + y * xLenght;
                    ind2 = ind1 + xLenght;

                    //first triangle
                    result.Add(new Triangle3F(points[ind1], points[ind2 + 1], points[ind2]));
                    //second triangle
                    result.Add(new Triangle3F(points[ind1], points[ind1 + 1], points[ind2 + 1]));
                }
            }

            //GetTreeNode(GeoMap.BBTree.Root, ref result);

            return result;
        }

        public void SaveToObj()
        {
            List<Vector3F> points = new List<Vector3F>();
            List<int> faces = new List<int>();
            List<byte> areas = new List<byte>();
            ushort minX = 0, minY = 0, maxX = GeoMap.WorldSize, maxY = GeoMap.WorldSize;
            int tableSize = GeoMap.WorldSize;
            float halfSize = tableSize / 2f;

            //adding point
            for (var y = minY; y < maxY; y++)
            {
                for (var x = minX; x < maxX; x++)
                {
                    points.Add(new Vector3F(x, y, GeoMap.Terrain.TerrainData[x / 2, y / 2]));
                }
            }

            //defining triangles
            int ind1 = 0;
            int ind2 = 0;
            int xLenght = tableSize;
            for (var y = 0; y < tableSize - 1; y++)
            {
                for (var x = 0; x < tableSize - 1; x++)
                {
                    ind1 = x + y * xLenght;
                    ind2 = ind1 + xLenght;

                    //first triangle
                    faces.Add(ind1);
                    faces.Add(ind2 + 1);
                    faces.Add(ind2);
                    //second triangle
                    faces.Add(ind1);
                    faces.Add(ind1 + 1);
                    faces.Add(ind2 + 1);
                }
            }
            GetTreeNode(GeoMap.BBTree.Root, ref points, ref faces, ref areas);
            using (var file = new BinaryWriter(File.Open($"./{this.GeoMap.WorldId}_map.raw", FileMode.Create)))
            {
                for (var y = 0; y < maxY; y++)
                {
                    for (var x = 0; x < maxX; x++)
                    {
                        file.Write((byte)(GeoMap.Terrain.TerrainData[x / 2, y / 2]));
                    }
                }
            }
            using (var file = new StreamWriter($"./{this.GeoMap.WorldId}.obj"))
            {
                foreach (var point in points)
                {
                    file.WriteLine($"v {point.X} {point.Z} {-point.Y}");
                }
                for (int i = 0; i < faces.Count; i += 3)
                {
                    file.WriteLine($"f {faces[i]} {faces[i + 1]} {faces[i + 2]}");
                }
            }
        }

        //public MeshGeometryVisual3D AllInOneMesh()
        //{
        //    List<Point3D> points = new List<Point3D>();
        //    List<int> faces = new List<int>();

        //    ushort minX = 0, minY = 0, maxX = GeoMap.WorldSize, maxY = GeoMap.WorldSize;
        //    int tableSize = GeoMap.WorldSize;
        //    float halfSize = tableSize / 2f;

        //    //adding point
        //    for (var y = minY; y < maxY; y++)
        //    {
        //        for (var x = minX; x < maxX; x++)
        //        {
        //            points.Add(new Point3D(x - minX - halfSize, y - minY - halfSize, GeoMap.Terrain.TerrainData[x / 2, y / 2]));
        //        }
        //    }

        //    //defining triangles
        //    int ind1 = 0;
        //    int ind2 = 0;
        //    int xLenght = tableSize;
        //    for (var y = 0; y < tableSize - 1; y++)
        //    {
        //        for (var x = 0; x < tableSize - 1; x++)
        //        {
        //            ind1 = x + y * xLenght;
        //            ind2 = ind1 + xLenght;

        //            //first triangle
        //            faces.Add(ind1);
        //            faces.Add(ind2 + 1);
        //            faces.Add(ind2);

        //            //second triangle
        //            faces.Add(ind1);
        //            faces.Add(ind1 + 1);
        //            faces.Add(ind2 + 1);
        //        }
        //    }

        //    GetTreeNode(GeoMap.BBTree.Root, ref points, ref faces);

        //    MeshGeometry3D mesh = new MeshGeometry3D();

        //    mesh.Positions = new Point3DCollection(points);
        //    mesh.TriangleIndices = new Int32Collection(faces);

        //    MeshGeometryVisual3D resultMesh = new MeshGeometryVisual3D()
        //    {
        //        MeshGeometry = mesh,
        //        BackMaterial = MaterialHelper.CreateMaterial(Colors.Gray),
        //        Material = MaterialHelper.CreateMaterial(Colors.Navy)
        //    };

        //    return resultMesh;
        //}
        void GetTreeNode(BBTree.BBNode node, ref List<Vector3F> points, ref List<int> faces, ref List<byte> areas)
        {
            foreach (var child in node.Children)
            {
                if (child.GeometryMesh != null)
                {
                    foreach (var face in child.GeometryMesh.Mesh.FacesPtr)
                    {
                        faces.Add(points.Count + face.V0); faces.Add(points.Count + face.V1); faces.Add(points.Count + face.V2);
                        areas.Add((child.Intentions & CollisionIntention.Walk) == CollisionIntention.Walk ? DtArea.WALKABLE : DtArea.NULL);
                    }
                    foreach (var point in child.GeometryMesh.Mesh.Points.Points)
                    {
                        Vector3F tpoint = child.Transformer.Transform(point);
                        points.Add(new Vector3F(tpoint.X, tpoint.Z, -tpoint.Y));
                    }
                }
                else
                {
                    GetTreeNode(child, ref points, ref faces, ref areas);
                }
            }
        }
        void GetTreeNode(BBTree.BBNode node, ref List<Triangle3F> points)
        {
            foreach (var child in node.Children)
            {
                if (child.GeometryMesh != null)
                {
                    Vector3F vector;
                    foreach (var face in child.GeometryMesh.Mesh.FacesPtr)
                    {
                        Triangle3F tri = new Triangle3F();
                        vector = child.Transformer.Transform(child.GeometryMesh.Mesh.Points.Points[face.V0]);
                        tri.Point0 = new Vector3F(vector.X, vector.Z, -vector.Y);
                        vector = child.Transformer.Transform(child.GeometryMesh.Mesh.Points.Points[face.V1]);
                        tri.Point1 = new Vector3F(vector.X, vector.Z, -vector.Y);
                        vector = child.Transformer.Transform(child.GeometryMesh.Mesh.Points.Points[face.V2]);
                        tri.Point2 = new Vector3F(vector.X, vector.Z, -vector.Y);
                        points.Add(tri);
                    }
                }
                else
                {
                    GetTreeNode(child, ref points);
                }
            }
        }
        public IEnumerable<MeshGeometryVisual3D> GeometryModels(out Dictionary<Model3D, string> _models)
        {
            _models = new Dictionary<Model3D, string>();
            List<MeshGeometryVisual3D> models = new List<MeshGeometryVisual3D>();
            GetTreeNode(GeoMap.BBTree.Root, ref models, ref _models);
            return models;
        }
        public MeshGeometryVisual3D TerrainGeometryModel()
        {
            ushort minX = 0, minY = 0, maxX = GeoMap.WorldSize, maxY = GeoMap.WorldSize;
            int tableSize = GeoMap.WorldSize;
            float halfSize = tableSize / 2f;

            // creation of the terrain
            MeshGeometry3D TerrainGeometryModel = new MeshGeometry3D();

            //adding point
            for (var y = minY; y < maxY; y++)
            {
                for (var x = minX; x < maxX; x++)
                {
                    Vector3F tCenter = new Vector3F(x, y, GeoMap.Terrain.TerrainData[x / 2, y / 2]);
                    if (ZoneMeshService.Instance.IsInZone(tCenter))
                    {
                        TerrainGeometryModel.Positions.Add(new Point3D(tCenter.X - minX - halfSize, tCenter.Y - minY - halfSize, tCenter.Z));
                    }
                }
            }

            //defining triangles
            int ind1 = 0;
            int ind2 = 0;
            int xLenght = tableSize;
            for (var y = 0; y < tableSize - 1; y++)
            {
                for (var x = 0; x < tableSize - 1; x++)
                {
                    ind1 = x + y * xLenght;
                    ind2 = ind1 + xLenght;
                    Vector3F tCenter = new Vector3F(x, y, GeoMap.Terrain.TerrainData[x / 2, y / 2]);
                    if (ZoneMeshService.Instance.IsInZone(tCenter))
                    {
                        //first triangle
                        TerrainGeometryModel.TriangleIndices.Add(ind1);
                        TerrainGeometryModel.TriangleIndices.Add(ind2 + 1);
                        TerrainGeometryModel.TriangleIndices.Add(ind2);

                        //second triangle
                        TerrainGeometryModel.TriangleIndices.Add(ind1);
                        TerrainGeometryModel.TriangleIndices.Add(ind1 + 1);
                        TerrainGeometryModel.TriangleIndices.Add(ind2 + 1);
                    }
                }
            }
            return new MeshGeometryVisual3D()
            {
                MeshGeometry = TerrainGeometryModel,
                Material = MaterialHelper.CreateMaterial(Colors.Green),
                BackMaterial = MaterialHelper.CreateMaterial(Colors.Gray)
            };
        }

        public void SetCollusion(string name, ushort collisionFlags)
        {
            SetTreeNode(GeoMap.BBTree.Root, name, collisionFlags);
        }

        void SetTreeNode(BBTree.BBNode node, string name, ushort coll)
        {
            foreach (var child in node.Children)
            {
                if (child.GeometryMesh != null && child.GeometryMesh.Name.Contains(name))
                {
                    child.Intentions = (CollisionIntention)coll;
                }
                else
                {
                    SetTreeNode(child, name, coll);
                }
            }
        }
        //public MeshGeometryVisual3D GetNavigationGraph()
        //{
        //    MeshGeometry3D NavigationGraphModel = new MeshGeometry3D();
        //    int tableSize = GeoMap.WorldSize;
        //    float halfSize = tableSize / 2f;
        //    var tile = GeoMap.NavMesh.GetTileAt(0, 0, 0);
        //    int count;
        //    foreach (var v in tile.Verts)
        //    {
        //        NavigationGraphModel.Positions.Add(new Point3D(v.X - halfSize, -v.Z - halfSize, v.Y));
        //    }
        //    foreach (var poly in tile.Polys)
        //    {
        //        count = NavigationGraphModel.Positions.Count;
        //        for (int i = 2; i < PathfindingCommon.VERTS_PER_POLYGON; i++)
        //        {
        //            if (poly.Verts[i] == 0)
        //                break;

        //            int vertIndex0 = poly.Verts[0];
        //            int vertIndex1 = poly.Verts[i - 1];
        //            int vertIndex2 = poly.Verts[i];

        //            if (PolyMesh.IsBoundaryEdge(poly.Neis[i]))
        //                continue;

        //            NavigationGraphModel.TriangleIndices.Add(vertIndex0);
        //            NavigationGraphModel.TriangleIndices.Add(vertIndex1);
        //            NavigationGraphModel.TriangleIndices.Add(vertIndex2);
        //        }
        //    }

        //    return new MeshGeometryVisual3D()
        //    {
        //        MeshGeometry = NavigationGraphModel,
        //        Material = MaterialHelper.CreateMaterial(Colors.Purple),
        //        BackMaterial = MaterialHelper.CreateMaterial(Colors.Gray)
        //    };
        //}

        void GetTreeNode(BBTree.BBNode node, ref List<MeshGeometryVisual3D> models, ref Dictionary<Model3D, string> _models)
        {
            MeshGeometryVisual3D meshVis;
            int tableSize = GeoMap.WorldSize;
            float halfSize = tableSize / 2f;
            foreach (var child in node.Children)
            {
                if(child.GeometryMesh != null)
                {
                    //Vector3F tCenter = child.Transformer.Transform(child.GeometryMesh.Center);
                    //if (ZoneMeshService.Instance.IsInZone(tCenter))
                    //{
                        meshVis = GetMesh(child.GeometryMesh, child.Transformer, child.Intentions);
                        models.Add(meshVis);
                        BoundingBoxVisual3D box = new BoundingBoxVisual3D();
                        var extent = child.BoundingBox.Extent;
                        var min = child.BoundingBox.Min;
                        box.BoundingBox = new Rect3D(min.X - halfSize, min.Y - halfSize, min.Z, extent.X, extent.Y, extent.Z);
                       // meshVis.Children.Add(box);
                        _models.Add(meshVis.Model, child.GeometryMesh.Name);
                    //}
                }
                else
                {
                    GetTreeNode(child, ref models, ref _models);
                }
            }
        }
        public MeshGeometryVisual3D GetMesh(string name)
        {
            return GetTreeNode(GeoMap.BBTree.Root, name);
        }
        MeshGeometryVisual3D GetTreeNode(BBTree.BBNode node, string name)
        {
            MeshGeometryVisual3D meshVis = null;
            foreach (var child in node.Children)
            {
                if (child.Children.Count == 0 && child.GeometryMesh.Name.Contains(name))
                {
                    meshVis = GetMesh(child.GeometryMesh, Transform3F.Identity, child.Intentions);
                    break;
                }
                else
                {
                    meshVis = GetTreeNode(child, name);
                }
            }
            return meshVis;
        }
        public MeshGeometryVisual3D GetMesh(GeometryMesh geometryMesh, Transform3F transformer, CollisionIntention Intentions = 0)
        {
            MeshGeometry3D mesh = new MeshGeometry3D();
            Vector3F vector;
            int tableSize = GeoMap.WorldSize;
            float halfSize = tableSize / 2f;
            foreach (var point in geometryMesh.Mesh.Points.Points)
            {
                vector = transformer.Matrix * point;
                mesh.Positions.Add(new Point3D(vector.X - halfSize, vector.Y - halfSize, vector.Z));
            }
            foreach (var face in geometryMesh.Mesh.Faces)
            {
                mesh.TriangleIndices.Add(face.V0);
                mesh.TriangleIndices.Add(face.V1);
                mesh.TriangleIndices.Add(face.V2);
            }
            MeshGeometryVisual3D result = new MeshGeometryVisual3D()
            {
                MeshGeometry = mesh,
                BackMaterial = MaterialHelper.CreateMaterial(Colors.Gray),
                Material = MaterialHelper.CreateMaterial(GetColor(Intentions))
            };
            return result;
        }
        public System.Windows.Media.Color GetColor(CollisionIntention collisionIntention)
        {
            System.Windows.Media.Color color = Colors.Orange;
            if ((CollisionIntention.Movable & collisionIntention) == CollisionIntention.Movable)
            {
                color = Colors.Blue;
            }
            else if ((CollisionIntention.Event & collisionIntention) == CollisionIntention.Event)
            {
                color = Colors.Pink;
            }
            else if ((CollisionIntention.Door & collisionIntention) == CollisionIntention.Door)
            {
                color = Colors.Magenta;
            }
            else if ((CollisionIntention.Walk & collisionIntention) == CollisionIntention.Walk)
            {
                color = Colors.Aqua;
            }
            else if ((CollisionIntention.Skill & collisionIntention) == CollisionIntention.Skill)
            {
                color = Colors.Yellow;
            }
            else if ((CollisionIntention.Material & collisionIntention) == CollisionIntention.Material)
            {
                color = Colors.Olive;
            }
            else if ((CollisionIntention.Physical & collisionIntention) == CollisionIntention.Physical)
            {
                color = Colors.OrangeRed;
            }
            return color;
        }
    }
}
