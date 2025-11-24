using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkHeader_750 : ChunkHeader
    {
        public override void Read(BinaryReader reader)
        {
            ChunkType = (ChunkTypeEnum)reader.ReadUInt32();
            Version = reader.ReadUInt32();
            Offset = reader.ReadUInt32();
            ID = reader.ReadInt32();
            Size = 0;
        }
    }
}
