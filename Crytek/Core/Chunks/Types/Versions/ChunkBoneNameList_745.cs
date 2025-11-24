using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkBoneNameList_745 : ChunkBoneNameList
    {
        public override void Read(BinaryReader b)
        {
            base.Read(b);
            NumEntities = b.ReadInt32();
            BoneNames = new string[NumEntities];
            for (int i = 0; i < NumEntities; i++)
            {
                BoneNames[i] = b.ReadCString();
            }
        }
    }
}
