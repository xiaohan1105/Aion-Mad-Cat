using HelixToolkit.Wpf;
using MathCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Xml.Serialization;

namespace GeoEngineViewer
{
    public sealed class ZoneMeshService
    {
        private static ZoneMeshService instance = null;
        private static readonly object padlock = new object();
        public static ZoneMeshService Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ZoneMeshService();
                    }
                    return instance;
                }
            }
        }
        private uint m_worldId;
        private ClientZones m_zone;
        public void LoadMap(uint worldId)
        {
            m_worldId = worldId;
            m_zone = (ClientZones)DeserializeTemplateXML(Path.Combine(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GeodataBuilder\bin\Debug\netcoreapp3.1\out", worldId.ToString() + ".xml"), typeof(ClientZones));
        }
        public bool IsInZone(Vector3F point)
        {
            return true;
            foreach (var zone in m_zone.SubZones.Zones)
            {
                if(zone.PointsInfo.IsInside(point.X, point.Y, point.Z))
                {
                    return true;
                }
            }

            return false;
        }
        public List<MeshGeometryVisual3D> GetNavMeshModel(int tableSize)
        {
            List<MeshGeometryVisual3D> list = new List<MeshGeometryVisual3D>();
            MeshGeometry3D NavigationGraphModel;
            float halfSize = tableSize / 2f;
            foreach (var zone in m_zone.SubZones.Zones)
            {
                NavigationGraphModel = new MeshGeometry3D();
                foreach (var point in zone.PointsInfo.Points.PointsData)
                {
                    NavigationGraphModel.Positions.Add(new Point3D(point.X - halfSize, point.Y - halfSize, zone.PointsInfo.Bottom));
                    NavigationGraphModel.Positions.Add(new Point3D(point.X - halfSize, point.Y - halfSize, zone.PointsInfo.Top));
                }
                for (int i = 0; i < zone.PointsInfo.Points.PointsData.Length; i++)
                {
                    //first triangle
                    NavigationGraphModel.TriangleIndices.Add(i); NavigationGraphModel.TriangleIndices.Add(i + 1); NavigationGraphModel.TriangleIndices.Add(i + 2);
                    //second triangle
                    NavigationGraphModel.TriangleIndices.Add(i + 2); NavigationGraphModel.TriangleIndices.Add(i + 3); NavigationGraphModel.TriangleIndices.Add(i + 4);
                }
                int last = zone.PointsInfo.Points.PointsData.Length * 2 - 1;
                //first triangle
                NavigationGraphModel.TriangleIndices.Add(last - 1); NavigationGraphModel.TriangleIndices.Add(last); NavigationGraphModel.TriangleIndices.Add(0);
                //second triangle
                NavigationGraphModel.TriangleIndices.Add(last); NavigationGraphModel.TriangleIndices.Add(0); NavigationGraphModel.TriangleIndices.Add(1);

                list.Add(new MeshGeometryVisual3D()
                {
                    MeshGeometry = NavigationGraphModel,
                    Material = MaterialHelper.CreateMaterial(Colors.Black, .5f),
                    BackMaterial = MaterialHelper.CreateMaterial(Colors.Black, .5f)
                });
            }

            return list;
        }
        static IGameWorldTemplateFile DeserializeTemplateXML(string filePath, Type destinationType)
        {
            IGameWorldTemplateFile file = DeserializeTemplate(new XmlSerializer(destinationType), File.OpenRead(filePath));
            file.PostDeserialize();
            return file;
        }
        static IGameWorldTemplateFile DeserializeTemplate(XmlSerializer ser, Stream stream)
        {
            return (IGameWorldTemplateFile)ser.Deserialize(stream);
        }
        public interface IGameWorldTemplateFile
        {
            void PostDeserialize();
            int GetSize();
        }
    }
}
