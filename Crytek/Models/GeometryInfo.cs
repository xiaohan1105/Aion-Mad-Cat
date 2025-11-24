using MathCore.Geometry3D;
using System.IO;

namespace Crytek.Models
{
    public class GeometryInfo
    {
        public Vertex[] Vertexes { get; set; }
        public UV[] UVs { get; set; }
        public Face[] Faces { get; set; }
        public UVFace[] UVFaces { get; set; }
        public VertexWeight[] VertexWeights { get; set; }
        public IRGBA[] RGBAColors { get; set; }
        public static GeometryInfo Read(BinaryReader b, uint NumVertexes, uint NumUVs, uint NumFace)
        {
            GeometryInfo result = new GeometryInfo
            {
                Vertexes = new Vertex[NumVertexes],
                UVs = new UV[NumUVs],
                Faces = new Face[NumFace]
            };
            for (int i = 0; i < NumVertexes; i++)
            {
                result.Vertexes[i] = Vertex.ReadByBinary(b);
            }
            for (int i = 0; i < NumFace; i++)
            {
                result.Faces[i] = Face.ReadByBinary(b);
            }
            for (int i = 0; i < NumUVs; i++)
            {
                result.UVs[i] = UV.ReadByBinary(b);
            }
            if (NumUVs != 0)
            {
                result.UVFaces = new UVFace[NumFace];
                for (int i = 0; i < NumFace; i++)
                {
                    result.UVFaces[i] = UVFace.ReadByBinary(b);
                }
            }
            return result;
        }
    }
}
