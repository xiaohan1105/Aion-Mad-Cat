using System.Collections.Generic;
using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkMeshSubsets_1 : ChunkMeshSubsets
    {
        public override void Read(BinaryReader b)
        {
            base.Read(b);
            NumMeshSubset = b.ReadUInt32();
            Params = new Dictionary<string, float>();
            for (int i = 0; i < NumMeshSubset; i++)
            {
                int unk1 = b.ReadInt32();//Unk 1
                Params.Add(b.ReadFString(0x20), b.ReadSingle());
                b.BaseStream.Position += 0x0C;
            }
        }
    }
}
