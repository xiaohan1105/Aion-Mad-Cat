using HelixToolkit.Wpf;
using MathCore;
using MathCore.Geometry3D;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace PointInPolygon
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Vertex[] vertices;
        Face[] faces;
        Dictionary<int, string> properties;
        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }
        void InitializeData()
        {
            using (var reader = new BinaryReader(File.OpenRead(@"C:\Users\Hikaru\Downloads\_AION_LIVE_MAP\map.450319\Worlds\lc1\MeshMaterial.Dat")))
            {
                int USUS = reader.ReadInt32();
                reader.BaseStream.Seek(128, SeekOrigin.Begin);
                int count = reader.ReadInt32();
                vertices = new Vertex[count];
                for (int i = 0; i < count; i++)
                {
                    vertices[i] = new Vertex
                    {
                        Position = new Vector3F
                        {
                            X = reader.ReadSingle(),
                            Y = reader.ReadSingle(),
                            Z = reader.ReadSingle()
                        }
                    };
                }
                count = reader.ReadInt32();
                faces = new Face[count];
                for (int i = 0; i < count; i++)
                {
                    faces[i] = new Face
                    {
                        V0 = reader.ReadUInt16(),
                        Material = reader.ReadUInt16(),
                        V1 = reader.ReadUInt16(),
                        V2 = reader.ReadUInt16()
                    };
                }
                for (int i = 0; i < count; i++)
                {
                    faces[i].SmGroup = reader.ReadByte();
                }
                count = reader.ReadInt32();
                properties = new Dictionary<int, string>();
                for (int i = 0; i < count; i++)
                {
                    int id = reader.ReadInt32();//EditorId
                    string prop = reader.ReadCString();//EditorClassName
                    prop += "    " + reader.ReadCString();//Npc Name
                    properties.Add(id, prop);
                    int id1 = reader.ReadInt32();
                    int id2 = reader.ReadInt32();
                    int id3 = reader.ReadInt32();
                    int id4 = reader.ReadInt32();
                    int id5 = reader.ReadInt32();
                }
            }
            MeshGeometry3D mesh = new MeshGeometry3D();
            foreach (var point in vertices)
            {
                mesh.Positions.Add(new Point3D(point.Position.X, point.Position.Y, point.Position.Z));
            }
            foreach (var face in faces)
            {
                if(face.SmGroup == 2)
                {
                    mesh.TriangleIndices.Add(face.V0);
                    mesh.TriangleIndices.Add(face.V1);
                    mesh.TriangleIndices.Add(face.V2);
                }
            }
            MeshGeometryVisual3D result = new MeshGeometryVisual3D()
            {
                MeshGeometry = mesh,
                BackMaterial = MaterialHelper.CreateMaterial(Colors.Gray),
                Material = MaterialHelper.CreateMaterial(Colors.Red)
            };
            MyMap.Children.Add(result);
        }
    }
    public static class ReaderHelper
    {
        public static String ReadFString(this BinaryReader binaryReader, Int32 stringLength)
        {
            Char[] chars = binaryReader.ReadChars(stringLength);

            for (Int32 i = 0; i < stringLength; i++)
            {
                if (chars[i] == 0)
                {
                    return new String(chars, 0, i);
                }
            }

            return new String(chars);
        }
        public static String ReadCString(this BinaryReader binaryReader)
        {
            Int32 stringLength = 0;

            while (binaryReader.ReadByte() != 0)
                stringLength++;

            binaryReader.BaseStream.Seek(0 - stringLength - 1, SeekOrigin.Current);

            Char[] chars = binaryReader.ReadChars(stringLength + 1);

            // If there is actually a string to read
            if (stringLength > 0)
            {
                return new String(chars, 0, stringLength);
            }

            return null;
        }
    }
}
