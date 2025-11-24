using MathCore;
using MathCore.Bounding;
using MathCore.Geometry3D;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MathCore.Bounding.Collison;
using System.Threading;

namespace GeoEngineCore
{
    public delegate void ProcessMeshDelegate(GeometryModel node, float percentage);
    public delegate void CompleteMeshDelegate(IEnumerable<GeometryModel> nodes);

    public delegate void ProcessMeshSaveDelegate(GeometryModel node, float percentage);
    public delegate void CompleteMeshSaveDelegate();
    public sealed class GeoMeshs
    {
        public event ProcessMeshDelegate LoadMeshProcess;
        public event CompleteMeshDelegate LoadedMeshProcess;

        public event ProcessMeshSaveDelegate SaveMeshProcess;
        public event CompleteMeshSaveDelegate SavedMeshProcess;
        public string FilePath { get; private set; }
        public float Version { get; private set; }
        public Dictionary<string, GeometryModel> Models { get; private set; }

        public static GeoMeshs Initialize(string filePath)
        {
            GeoMeshs geoMeshs = new GeoMeshs();
            geoMeshs.FilePath = filePath;
            geoMeshs.Models = new Dictionary<string, GeometryModel>();

            using (var geo = new BinaryReader(File.OpenRead(filePath)))
            {
                short nameLenght;
                short modelCount;
                geoMeshs.Version = geo.ReadSingle();
                while (geo.BaseStream.Position < geo.BaseStream.Length)
                {
                    nameLenght = geo.ReadInt16();
                    GeometryModel model = new GeometryModel(Encoding.UTF8.GetString(geo.ReadBytes(nameLenght)));
                    modelCount = geo.ReadInt16();

                    GeometryMesh[] geometries = new GeometryMesh[modelCount];
                    for (int i = 0; i < modelCount; i++)
                    {
                        Mesh mesh = new Mesh();
                        int vertexCount = geo.ReadInt32();
                        mesh.Vertexes = new Vertex[vertexCount];
                        for (int j = 0; j < vertexCount; j++)
                        {
                            mesh.Vertexes[j] = new Vertex
                            {
                                Position = new Vector3F(geo.ReadSingle(), geo.ReadSingle(), geo.ReadSingle()),
                                Normal = new Vector3F(geo.ReadSingle(), geo.ReadSingle(), geo.ReadSingle()),
                            };
                        }
                        int trianglesCount = geo.ReadInt32();
                        mesh.Faces = new Face[trianglesCount];
                        for (int j = 0; j < trianglesCount; j++)
                        {
                            mesh.Faces[j] = new Face { V0 = geo.ReadInt16(), V1 = geo.ReadInt16(), V2 = geo.ReadInt16(), Material = geo.ReadInt16() };
                        }
                        geometries[i] = new GeometryMesh(model, mesh, (CollisionIntention)geo.ReadUInt16());
                    }
                    model.AddMeshs(geometries);
                    geoMeshs.LoadMeshProcess?.Invoke(model, geo.BaseStream.Position / (float)geo.BaseStream.Length * 100f);
                    model.UpdateBoundingBox();
                    geoMeshs.Models.Add(model.Name, model);
                }
            }
            geoMeshs.LoadedMeshProcess?.Invoke(geoMeshs.Models.Values);
            return geoMeshs;
        }
        public void SaveMeshs(BBTree bBTree)
        {
            SaveMeshs(bBTree, CancellationToken.None);
        }
        public void SaveMeshs(BBTree bBTree, CancellationToken cancellationToken)
        {
            //bBTree.TraverseMesh((node) =>
            //{
            //    if (node.NodeAction == BBTree.NodeAction.MeshDelete && Models.ContainsKey(node.GeometryMesh.ParentModel.Name))
            //    {
            //        //var model = Models[node.GeometryMesh.ParentModel.Name];
            //        //model.GeometryMeshs.Remove(node.GeometryMesh);
            //        //if (model.GeometryMeshs.Count == 0)
            //        //{
            //        //    Models.Remove(model.Name);
            //        //}
            //    }
            //});
            using (var writer = new BinaryWriter(File.Create(FilePath + "_save.geo")))
            {
                foreach (var model in Models.Values)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        goto cancel;
                    }
                    byte[] meshFileNameBytes = Encoding.ASCII.GetBytes(model.Name);
                    // mesh file name size
                    writer.Write((short)meshFileNameBytes.Length);
                    // file name
                    writer.Write(meshFileNameBytes);
                    // size
                    writer.Write((short)model.GeometryMeshs.Length);

                    foreach (var mesh in model.GeometryMeshs)
                    {
                        if (cancellationToken.IsCancellationRequested)
                        {
                            goto cancel;
                        }
                        writer.Write(mesh.Mesh.Vertexes.Length);
                        foreach (var vertex in mesh.Mesh.Vertexes)
                        {
                            writer.Write(vertex.Position.X);
                            writer.Write(vertex.Position.Y);
                            writer.Write(vertex.Position.Z);

                            writer.Write(vertex.Normal.X);
                            writer.Write(vertex.Normal.Y);
                            writer.Write(vertex.Normal.Z);
                        }
                        writer.Write(mesh.Mesh.Faces.Length);
                        foreach (var face in mesh.Mesh.Faces)
                        {
                            writer.Write((short)face.V0);
                            writer.Write((short)face.V1);
                            writer.Write((short)face.V2);
                            writer.Write((short)face.Material);
                        }

                        writer.Write((ushort)mesh.CollisionFlags);
                    }
                }
            }
        cancel:
            if (cancellationToken.IsCancellationRequested)
            {
                File.Delete(FilePath + "_save.geo");
            }
        }
    }
}
