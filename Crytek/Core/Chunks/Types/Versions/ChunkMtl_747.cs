using Crytek.Models;
using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    // cccc000c:  provides Material name as used in the .mtl file
    // Block size: 2560 bytes
    public class ChunkMtl_747 : ChunkMtl
    {
        public override void Read(BinaryReader b)
        {
            base.Read(b);
            Material = Material.Read(b);
            Material.ID = ID;
            if (Material.MatType == MtlType.MULTI)
            {
                NumChildren = b.ReadInt32();
                Reserved1 = b.ReadInt64();
                b.BaseStream.Position += 2400;
                for (int i = 0; i < NumChildren; i++)
                {
                    ChildIDs.Add(b.ReadInt32());
                }
            }
        }
    }
}
