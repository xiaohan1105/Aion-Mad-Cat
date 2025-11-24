using Crytek.Models;
using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkMesh_744 : ChunkMesh
    {
        public override void Read(BinaryReader b)
        {
            base.Read(b);
            HasVertexWeights = b.ReadByte() == 1;
            HasVertexColors = b.ReadByte() == 1;
            Reserved1 = b.ReadByte();
            Reserved2 = b.ReadByte();
            NumVertexes = b.ReadUInt32();
            NumUVs = b.ReadUInt32();
            NumFace = b.ReadUInt32();
            VertAnims = b.ReadInt32();

            Geometry = GeometryInfo.Read(b, NumVertexes, NumUVs, NumFace);
        }
    }
}
