using Crytek;
using Crytek.Core.Chunks.Types;
using Crytek.FileFormats.Level;
using Crytek.FileFormats.Pak;
using Crytek.FileFormats.Xml;
using Crytek.FileFormats.Xml.Binary;
using GeodataBuilder.Models;
using GeoEngineCore.Models.Geometry;
using MathCore;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace GeodataBuilder.Processes
{
    public class AionLevelsProcess : IProcess
    {
        public static float Version = 1.0f;
        static string aionClientPath = @"E:\Aion 5.8 Clear GF";
        // @Option(name = "-o", usage = "Path to the output folder. If not set ./out folder will be used", metaVar = "PATH")
        public string outputPath = "out";

        // @Option(name = "-lvl", usage = "Set exect level Id e.g. 110010000", metaVar = "LVLID")
        public string levelId = null;

        // generate .nav navmesh files.
        public bool generateNav = false;

        // if true, skip generating .nav files that already exist.
        public bool skipExistingNav = false;

        // Build and generate world and meshes .geo files. this is the main option required for generating
        // geo data.
        public bool generateGeo = true;

        // Create door models, 2 states each.
        public bool generateDoors = false;

        // @Option(name = "-no_h32", usage = "Do not include *.h32 data into *.geo file")
        public bool noH32 = true;

        // @Option(name = "-no_mesh", usage = "Do not generate mesh.geo file")
        public bool noMesh = false;

        public string[] filterMap = new[] { "" };
        private HashSet<string> m_requiredCgfs { get; set; } = new HashSet<string>();
        private HashSet<string> m_loadedCgfs { get; set; } = new HashSet<string>();
        private HashSet<string> m_emptyCgfs { get; set; } = new HashSet<string>();
        private List<WorldGeoFileBuilder> _worldGeoBuilders = new List<WorldGeoFileBuilder>();

        public static Dictionary<string, GeometryModel> Models = new Dictionary<string, GeometryModel>();
        ClientMaterials clientMaterials;
        public void Process()
        {
            if (!Directory.Exists(aionClientPath))
                throw new FileNotFoundException($"Aion client installation path [{aionClientPath}] doesn't exist or not a folder path");

            var meshesDir = new DirManager(aionClientPath, new[] { @"levels", @"objects" });
            Console.WriteLine("  Done.");
            ClientWorlds worlds = LoadWorldData();
            clientMaterials = LoadMaterials();

            var subdirs = Directory.EnumerateDirectories(Path.Combine(aionClientPath, "Levels"))
                    .Select(fulldir => Path.GetFileName(fulldir))
                    .Where(dir => !dir.Equals("common", StringComparison.InvariantCultureIgnoreCase));
            var levelsDir = new DirManager(Path.Combine(aionClientPath, "Levels"), subdirs);

            Console.WriteLine("  Processing levels...");
            if (generateGeo)
            {
                int curFolderIndex = 0;
                foreach (var data in worlds.WorldDatas)
                {
                    curFolderIndex++;
                    string clientLevelId = data.Id.ToString();
                    string levelFolder = data.WorldName.ToLower();

                    //if (!filterMap.Contains(clientLevelId))
                    //    continue;

                    Console.WriteLine($"    [{clientLevelId}] - ({curFolderIndex}/{worlds.WorldDatas.Count}) - {levelFolder} ...");

                    Console.WriteLine("      Parsing leveldata.xml ...");
                    LevelData levelData = LevelDataLoader.Load(levelsDir, levelFolder);
                    if (levelData == null)
                    {
                        Console.WriteLine("      Not found leveldata.xml!");
                        continue;
                    }
                    BrushLst brushLst = null;
                    if (levelsDir.Exists(Path.Combine(levelFolder, "brush.lst")))
                    {
                        Console.WriteLine("      Parsing brush.lst ... ");
                        using (var stream = levelsDir.OpenFile(Path.Combine(levelFolder, "brush.lst")))
                            brushLst = new BrushLst(stream);
                    }
                    ObjectsLst objectsLst = null;
                    if (levelsDir.Exists(Path.Combine(levelFolder, "objects.lst")))
                    {
                        Console.WriteLine("      Parsing objects.lst ... ");
                        using (var stream = levelsDir.OpenFile(Path.Combine(levelFolder, "objects.lst")))
                            objectsLst = new ObjectsLst(stream, levelData.LevelInfo.HeightmapXSize);
                    }

                    DoorLoader doorLoader = new DoorLoader(levelsDir, levelFolder);

                    // keep track of all required cgfs
                    if (brushLst != null)
                        m_requiredCgfs.UnionWith(brushLst.BrushInfoList.Select(o => PakUtil.NormalizeFilename(o.Filename)));
                    if (objectsLst != null)
                        m_requiredCgfs.UnionWith(levelData.Vegetation.Objects.Select(o => PakUtil.NormalizeFilename(o.FileName)));

                    m_requiredCgfs.UnionWith(doorLoader.DoorEntryList.Select(d => PakUtil.NormalizeFilename(d.Properties.ObjectAnimatedModel) + "#door"));

                    TerrainH32 h32Terrain = null;
                    if (levelsDir.Exists(Path.Combine(levelFolder, @"terrain\land_map.h32")))
                    {
                        using (var landMapStream = levelsDir.OpenFile(Path.Combine(levelFolder, @"terrain\land_map.h32")))
                        {
                            if (landMapStream != null)
                            {
                                h32Terrain = new TerrainH32(landMapStream);
                            }
                        }
                    }
                    var w = new WorldGeoFileBuilder(clientLevelId, levelFolder, h32Terrain, brushLst, objectsLst, doorLoader, levelData);

                    // these will be processed after meshs
                    _worldGeoBuilders.Add(w);
                    Console.WriteLine("    Done.");
                }
                Console.WriteLine("  Done.");
                if (!noMesh)
                {
                    Console.WriteLine("  Generating meshs.geo ...");

                    int meshesSaved = 0;
                    string meshesGeoFile = Path.Combine("./out", "meshs.geo");
                    using (var meshesGeoDataStream = new BinaryWriter(File.Open(meshesGeoFile, FileMode.Create)))
                    {
                        meshesGeoDataStream.Write(Version);
                        foreach (string s in m_requiredCgfs)
                        {
                            string[] cgfPath = PakUtil.NormalizeFilename(s).Split('#');
                            if (!meshesDir.Exists(cgfPath[0]))
                            {
                                Console.WriteLine("    Cgf not found: " + cgfPath[0]);
                                continue;
                            }
                            using (var cgfStream = meshesDir.OpenFile(cgfPath[0]))
                            {
                                AddToMeshesGeo(PakUtil.NormalizeFilename(s), new CryEngine(cgfStream), meshesGeoDataStream);
                            }
                            meshesSaved++;
                        }
                    }

                    Console.WriteLine("  Done. " + meshesSaved + "/" + m_requiredCgfs.Count + " meshes saved.");

                }
                // -----------------------------------
                Console.WriteLine("  Writing world.geo files ...");
                int wc = 0;
                foreach (var w in _worldGeoBuilders)
                {
                    wc++;
                    //if (!filterMap.Contains(w.ClientLevelId))
                    //    continue;
                    Console.Write($"      Creating {w.ClientLevelId}.geo file [{wc}/{_worldGeoBuilders.Count}]... ");
                    w.CreateWorldGeoFile("./out", m_loadedCgfs, m_emptyCgfs);
                    Console.WriteLine("   Done.");
                }
                Console.WriteLine("  Done.");
            }
            if (generateNav)
            {
                Console.WriteLine("  Generating NavMesh data...");
                var start = DateTime.Now;
                //NavMeshProcess navMeshProcess = new NavMeshProcess(outputPath, _worldGeoBuilders, filterMap);
                //navMeshProcess.Process();
                Console.WriteLine("    NavMesh processing time: " + (DateTime.Now - start));
            }
        }
        private ClientWorlds LoadWorldData()
        {
            PakReader reader = new PakReader(Path.Combine(aionClientPath, "Data\\world\\World.pak"));
            XmlSerializer ser = new XmlSerializer(typeof(ClientWorlds));
            Console.WriteLine("  Generating available levels list...");
            return (ClientWorlds)ser.Deserialize(new MemoryStream(reader.GetFile("WorldId.xml")));
        }
        private ClientMaterials LoadMaterials()
        {
            PakReader reader = new PakReader(Path.Combine(aionClientPath, "Data\\Material\\Material.pak"));
            XmlSerializer ser = new XmlSerializer(typeof(ClientMaterials));
            Console.WriteLine("  Generating available materials list...");
            ClientMaterials result;
            using (var mem = new MemoryStream(reader.GetFile("materials.xml")))
            {
                result = (ClientMaterials)ser.Deserialize(BinaryXmlDecoder.Decode(new BinaryReader(mem)));
            }
            return result;
        }
        static ushort GetCollisonMask(ChunkNode node, bool door, bool material, bool movable, bool eventt)
        {
            ushort result = (ushort)CollisionIntention.All;
            result ^= (ushort)CollisionIntention.Walk;
            if ((node.MatID != -1 && node.MaterialChunk.Name.ToLower().Contains("nowalk")) || node.Name.ToLower().Contains("nowalk"))
            {
                //result ^= (ushort)CollisionIntention.Walk;
                result ^= (ushort)CollisionIntention.Skill;
            }
            if (!door)
            {
                result ^= (ushort)CollisionIntention.Door;
            }
            if (!material)
            {
                result ^= (ushort)CollisionIntention.Material;
            }
            if (!eventt)
            {
                result ^= (ushort)CollisionIntention.Event;
            }
            if (!movable)
            {
                result ^= (ushort)CollisionIntention.Movable;
            }
            return result;
        }
        static IEnumerable<ChunkNode> GetColliders(IEnumerable<ChunkNode> nodes)
        {
            List<ChunkNode> results = new List<ChunkNode>();
            List<string> names = new List<string>();
            foreach (var node in nodes)
            {
                if (node.Name.ToLower() == "col" || node.Name.ToLower().Contains("col0") || node.Name.ToLower().Contains("col"))
                {
                    if (node.ObjectChunk.ChunkType == ChunkTypeEnum.Helper)
                    {
                        if (node.AllChildNodes != null)
                        {
                            foreach (var child in node.AllChildNodes)
                            {
                                if (!names.Contains(child.Name))
                                {
                                    results.Add(child);
                                    names.Add(child.Name);
                                    //Console.WriteLine("Col child name: " + child.Name + " parent: " + node.Name);
                                }
                            }
                            continue;
                        }
                    }
                    results.Add(node);
                    names.Add(node.Name);
                    //Console.WriteLine("Col name: " + node.Name);
                }
                else if (node.MatID != -1)
                {
                    if (node.MaterialChunk.MatType == MtlType.STANDARD)
                    {
                        if (node.MaterialChunk.Material.DynBounce == 1f)
                        {
                            if (!names.Contains(node.Name))
                            {
                                results.Add(node);
                                names.Add(node.Name);
                                //Console.WriteLine("Col name: " + node.Name);
                            }
                        }
                    }
                    else if (node.MaterialChunk.MatType == MtlType.MULTI)
                    {
                        foreach (var material in node.MaterialChunk.ChildMaterials)
                        {
                            if (material.Material.DynBounce == 1f)
                            {
                                if (!names.Contains(node.Name))
                                {
                                    results.Add(node);
                                    names.Add(node.Name);
                                    goto exit;
                                    //Console.WriteLine("Col name: " + node.Name);
                                }
                            }
                        }
                    exit:;
                    }
                }
            }
            return results;
        }
        private void AddToMeshesGeo(string cgfPath, CryEngine cgfFile, BinaryWriter meshesGeoDataStream)
        {
            string[] tags = cgfPath.Split('#');
            // process each unique filename only once.
            if (m_loadedCgfs.Contains(tags[0]))
            {
                return;
                //throw new InvalidOperationException("input should have been deduped already");
            }
            m_loadedCgfs.Add(tags[0]);

            try
            {
                // collect not empty, collidable meshes.
                var meshesPack = GetColliders(cgfFile.NodeMap.Values);
                if (meshesPack.Count() > 0)
                {
                    WriteToMeshsGeo(tags[0], GetColliders(cgfFile.NodeMap.Values), meshesGeoDataStream, tags.Length > 1 ? tags[1] == "door" : false);
                }
                else
                {
                    m_emptyCgfs.Add(tags[0]);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("***     ERROR: Cannot process mesh: " + e);
            }
        }
        private void WriteToMeshsGeo(string cgfFileName, IEnumerable<ChunkNode> nodes, BinaryWriter meshesGeoDataStream, bool door = false)
        {
            if (nodes.Count() != 0)
            {
                short count = (short)nodes.Count(n => ((ChunkMesh)n.ObjectChunk).Geometry.Vertexes.Length > 0);
                if (count == 0)
                {
                    m_loadedCgfs.Remove(cgfFileName);
                    return;
                }
                Mesh meshModel;
                GeometryModel nodeModel = new GeometryModel(cgfFileName);
                List<Vertex> vertexs;
                byte[] meshFileNameBytes = Encoding.ASCII.GetBytes(cgfFileName);
                // mesh file name size
                meshesGeoDataStream.Write((short)meshFileNameBytes.Length);
                // file name
                meshesGeoDataStream.Write(meshFileNameBytes);
                // size
                meshesGeoDataStream.Write(count);
                int i = 0;
                foreach (var node in nodes)
                {
                    ChunkMesh mesh = node.ObjectChunk as ChunkMesh;
                    if (mesh.Geometry.Vertexes.Length == 0)
                    {
                        continue;
                    }
                    vertexs = new List<Vertex>();
                    // vertices
                    meshesGeoDataStream.Write((int)mesh.Geometry.Vertexes.Length);
                    foreach (var vertex in mesh.Geometry.Vertexes)
                    {
                        Vector3F transformed = node.GetTransform(vertex.Position) / 100f;

                        //vertexs.Add(vertex);
                        meshesGeoDataStream.Write(transformed.X);
                        meshesGeoDataStream.Write(transformed.Y);
                        meshesGeoDataStream.Write(transformed.Z);

                        //normals.Points.Add(vertex.Normal);
                        meshesGeoDataStream.Write(vertex.Normal.X);
                        meshesGeoDataStream.Write(vertex.Normal.Y);
                        meshesGeoDataStream.Write(vertex.Normal.Z);
                    }
                    // triangles
                    meshesGeoDataStream.Write((int)mesh.Geometry.Faces.Length);
                    bool hasMaterial = false;
                    foreach (Face meshFace in mesh.Geometry.Faces)
                    {
                        meshesGeoDataStream.Write((short)meshFace.V0);
                        meshesGeoDataStream.Write((short)meshFace.V1);
                        meshesGeoDataStream.Write((short)meshFace.V2);
                        meshesGeoDataStream.Write((short)meshFace.Material);
                        if (meshFace.Material != 0)
                        {
                            if (clientMaterials.Materials.Count(m => m.id == meshFace.Material && m.skill_name != null) > 0)
                                hasMaterial = true;
                        }
                    }
                    //meshModel = new Mesh(polygon, normals, mesh.Geometry.Faces);
                    ushort coll = GetCollisonMask(node, door, hasMaterial, node.PosCtrlID != -1 || node.RotCtrlID != -1 || node.SclCtrlID != -1, false);
                    meshesGeoDataStream.Write((short)coll);
                    //nodeModel.AddMesh(new GeometryMesh(nodeModel, meshModel, (CollisionIntention)coll));
                }
                //nodeModel.UpdateBoundingBox();
                Models.Add(cgfFileName, nodeModel);
            }
        }
    }
}
