using Crytek.FileFormats.Level;
using Crytek.FileFormats.Pak;
using Crytek.FileFormats.Xml;
using GeodataBuilder.Processes;
using GeoEngineCore.Models.Geometry;
using MathCore;
using MathCore.Bounding;
using MathCore.Geometry3D.Bounding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GeodataBuilder.Models
{
    public class WorldGeoFileBuilder
    {
        public string ClientLevelId { get; private set; }
        public string LevelFolder { get; private set; }
        public TerrainH32 LandMapH32 { get; private set; }
        BrushLst m_brushLst;
        ObjectsLst m_objectsLst;
        DoorLoader DoorList { get; set; }
        LevelData LevelData { get; set; }
        public BBTree BBTree { get; set; }
        public WorldGeoFileBuilder(string clientLevelId, string levelFolder, TerrainH32 landMapH32, BrushLst brushLst, ObjectsLst objectsLst, DoorLoader doorList, LevelData levelData)
        {
            ClientLevelId = clientLevelId;
            LevelFolder = levelFolder;
            LandMapH32 = landMapH32;
            m_brushLst = brushLst;
            m_objectsLst = objectsLst;
            DoorList = doorList;
            LevelData = levelData;
        }

        public void CreateWorldGeoFile(string outputPath, HashSet<string> loadedCgfs, HashSet<string> emptyCgfs)
        {
            string geoFile = Path.Combine("./out", ClientLevelId + ".geo");
            using (var geoDataStream = new BinaryWriter(File.Open(geoFile, FileMode.Create)))
            {
                geoDataStream.Write(uint.Parse(ClientLevelId));
                geoDataStream.Write(AionLevelsProcess.Version);
                if (LandMapH32 != null)
                {
                    // mesh exists
                    geoDataStream.Write((byte)1);
                    var pointsSize = LandMapH32.vertices.Count;
                    geoDataStream.Write((int)(pointsSize));
                    // Convert terrain
                    try
                    {
                        foreach (var point in LandMapH32.vertices)
                        {
                            geoDataStream.Write((short)point.Z);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("ERROR: Cannot convert terrain.\nException: " + e);
                        return;
                    }
                }
                else
                {
                    geoDataStream.Write((byte)0);
                    geoDataStream.Write((short)0);
                }
                byte[] meshFileNameBytes;
                int i = 0;
                //bu_l_teleport_01a.cgf
                if (m_brushLst != null)
                {
                    foreach (var brush in m_brushLst.BrushEntries)
                    {
                        var info = m_brushLst.BrushInfoList[brush.MeshIdx];
                        string meshFileName = PakUtil.NormalizeFilename(info.Filename);
                        if (meshFileName.Contains("bu_l_teleport_01a"))
                        {

                        }
                        if (ShouldSkipMesh(meshFileName, loadedCgfs, emptyCgfs))
                            continue;
                        i++;
                        meshFileNameBytes = Encoding.ASCII.GetBytes(meshFileName);

                        // mesh file name size
                        geoDataStream.Write((short)meshFileNameBytes.Length);
                        // file name
                        geoDataStream.Write(meshFileNameBytes);

                        // transform matrix
                        geoDataStream.Write((float)brush.TransformMatrix.M11);
                        geoDataStream.Write((float)brush.TransformMatrix.M21);
                        geoDataStream.Write((float)brush.TransformMatrix.M31);

                        geoDataStream.Write((float)brush.TransformMatrix.M12);
                        geoDataStream.Write((float)brush.TransformMatrix.M22);
                        geoDataStream.Write((float)brush.TransformMatrix.M32);

                        geoDataStream.Write((float)brush.TransformMatrix.M13);
                        geoDataStream.Write((float)brush.TransformMatrix.M23);
                        geoDataStream.Write((float)brush.TransformMatrix.M33);

                        geoDataStream.Write((float)brush.TransformMatrix.M14);
                        geoDataStream.Write((float)brush.TransformMatrix.M24);
                        geoDataStream.Write((float)brush.TransformMatrix.M34);

                        geoDataStream.Write((short)brush.EventType);
                    }
                }
                if (m_objectsLst != null)
                {
                    foreach (var item in m_objectsLst.ObjectEntryList)
                    {
                        string meshFileName = LevelData.Vegetation.Objects[item.ObjectId].FileName.ToLowerInvariant().Replace("/", "\\");

                        if (meshFileName.Contains("bu_l_teleport_01a"))
                        {

                        }

                        if (ShouldSkipMesh(meshFileName, loadedCgfs, emptyCgfs))
                            continue;

                        meshFileNameBytes = Encoding.ASCII.GetBytes(meshFileName);

                        // mesh file name size
                        geoDataStream.Write((short)meshFileNameBytes.Length);
                        // file name
                        geoDataStream.Write(meshFileNameBytes);

                        Matrix4F matrix = Matrix4F.CreateRotationZ(MathFunctions.DegToRad(item.Heading)) * Matrix4F.CreateTranslation(item.Position) * Matrix4F.CreateScale(item.Scale);
                        // transform
                        geoDataStream.Write((float)matrix.M11);
                        geoDataStream.Write((float)matrix.M21);
                        geoDataStream.Write((float)matrix.M31);

                        geoDataStream.Write((float)matrix.M12);
                        geoDataStream.Write((float)matrix.M22);
                        geoDataStream.Write((float)matrix.M32);

                        geoDataStream.Write((float)matrix.M13);
                        geoDataStream.Write((float)matrix.M23);
                        geoDataStream.Write((float)matrix.M33);

                        geoDataStream.Write((float)matrix.M14);
                        geoDataStream.Write((float)matrix.M24);
                        geoDataStream.Write((float)matrix.M34);

                        geoDataStream.Write((short)0);
                    }
                }
                foreach (var door in DoorList.DoorEntryList)
                {
                    string meshFileName = door.Properties.ObjectAnimatedModel.ToLowerInvariant().Replace("/", "\\");

                    if (ShouldSkipMesh(meshFileName, loadedCgfs, emptyCgfs))
                        continue;

                    meshFileNameBytes = Encoding.ASCII.GetBytes(meshFileName);

                    // mesh file name size
                    geoDataStream.Write((short)meshFileNameBytes.Length);
                    // file name
                    geoDataStream.Write(meshFileNameBytes);
                    Matrix4F matrix = door.Matrix;

                    // transform
                    geoDataStream.Write((float)matrix.M11);
                    geoDataStream.Write((float)matrix.M21);
                    geoDataStream.Write((float)matrix.M31);

                    geoDataStream.Write((float)matrix.M12);
                    geoDataStream.Write((float)matrix.M22);
                    geoDataStream.Write((float)matrix.M32);

                    geoDataStream.Write((float)matrix.M13);
                    geoDataStream.Write((float)matrix.M23);
                    geoDataStream.Write((float)matrix.M33);

                    geoDataStream.Write((float)matrix.M14);
                    geoDataStream.Write((float)matrix.M24);
                    geoDataStream.Write((float)matrix.M34);

                    geoDataStream.Write((short)0);
                }
            }
        }
        private bool ShouldSkipMesh(string meshFileName, HashSet<string> loadedCgfs, HashSet<string> emptyCgfs)
        {
            string normalizedFilename = PakUtil.NormalizeFilename(meshFileName);
            if (!loadedCgfs.Contains(normalizedFilename))
            {
                Console.WriteLine("*  Warning! cgf was not loaded: " + normalizedFilename);
                return true;
            }
            else if (emptyCgfs.Contains(normalizedFilename))
            {
                return true;
            }
            return false;
        }
    }
}
