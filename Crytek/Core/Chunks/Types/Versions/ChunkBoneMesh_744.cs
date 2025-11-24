using Crytek.Models;
using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkBoneMesh_744 : ChunkBoneMesh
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

            if (HasVertexWeights)
            {
                Geometry.VertexWeights = new VertexWeight[NumVertexes];
                VertexWeight weight;
                for (int i = 0; i < NumVertexes; i++)
                {
                    weight = new VertexWeight();
                    weight.NumBoneLinks = b.ReadUInt32();
                    weight.BoneLinks = new BoneLink[weight.NumBoneLinks];
                    for (int j = 0; j < weight.NumBoneLinks; j++)
                    {
                        weight.BoneLinks[j] = BoneLink.Read(b);
                    }
                    Geometry.VertexWeights[i] = weight;
                }
            }
            if (HasVertexColors)
            {
                Geometry.RGBAColors = new IRGBA[NumVertexes];
                for (int i = 0; i < NumVertexes; i++)
                {
                    Geometry.RGBAColors[i] = IRGBA.Read(b);
                }
            }
        }
    }
}
