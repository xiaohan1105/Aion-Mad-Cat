using GeoEngineCore;
using GeoEngineCore.Models;
using GeoEngineCore.Models.Geometry;
using GeoLevelEditorCore.Models.Enums;
using MathCore.Bounding.Collison;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace GeoLevelEditorCore.Models
{
    public class EditorWorldGeo : WorldGeo
    {
        #region Properties
        public GeoBBTree GeoBBTree => (GeoBBTree)m_bBTree;
        public bool Loaded = false;
        #endregion
        public EditorWorldGeo(GeoMeshs geoMeshs) : base(geoMeshs)
        {
            m_bBTree = new GeoBBTree();
        }
        public virtual void SaveGeoMap()
        {
            SaveGeoMap(CancellationToken.None);
        }
        public virtual void SaveGeoMap(CancellationToken cancellationToken)
        {
            using (var writer = new BinaryWriter(File.Create(Path.Combine(Path.GetDirectoryName(m_geoMeshs.FilePath), WorldId + ".geo"))))
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    goto cancel;
                }
                writer.Write(WorldId);
                if (Terrain.TerrainData.Length == 2)
                {
                    writer.Write((byte)0);
                    writer.Write((short)0);
                }
                else
                {
                    writer.Write((byte)1);
                    writer.Write(Terrain.TerrainData.Length);
                    for (int i = 0; i < WorldSize / 2; i++)
                    {
                        for (int j = 0; j < WorldSize / 2; j++)
                        {
                            //writer.Write(Terrain.TerrainData[i, j]);
                        }
                    }
                }
                List<int> exists = new List<int>();
                byte[] meshFileNameBytes;
                GeoBBTree.TraverseMesh((node) =>
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        return false;
                    }
                    if (exists.Contains(node.MapObjectId) || node.NodeAction != NodeAction.None) return true;

                    if (!m_geoMeshs.Models.ContainsKey(node.GeometryMesh.ParentModel.Name)) return true;

                    meshFileNameBytes = Encoding.ASCII.GetBytes(node.GeometryMesh.ParentModel.Name);

                    // mesh file name size
                    writer.Write((short)meshFileNameBytes.Length);
                    // file name
                    writer.Write(meshFileNameBytes);

                    // transform matrix
                    writer.Write((float)node.Transformer.Matrix.M11);
                    writer.Write((float)node.Transformer.Matrix.M21);
                    writer.Write((float)node.Transformer.Matrix.M31);

                    writer.Write((float)node.Transformer.Matrix.M12);
                    writer.Write((float)node.Transformer.Matrix.M22);
                    writer.Write((float)node.Transformer.Matrix.M32);

                    writer.Write((float)node.Transformer.Matrix.M13);
                    writer.Write((float)node.Transformer.Matrix.M23);
                    writer.Write((float)node.Transformer.Matrix.M33);

                    writer.Write((float)node.Transformer.Matrix.M14);
                    writer.Write((float)node.Transformer.Matrix.M24);
                    writer.Write((float)node.Transformer.Matrix.M34);

                    writer.Write((ushort)node.EventType);

                    node.NodeAction = NodeAction.None;
                    exists.Add(node.MapObjectId);

                    return true;
                });
            }
        cancel:
            if (cancellationToken.IsCancellationRequested)
            {
                File.Delete(Path.Combine(Path.GetDirectoryName(m_geoMeshs.FilePath), (WorldId + 50).ToString() + ".geo"));
            }
        }
    }
}
