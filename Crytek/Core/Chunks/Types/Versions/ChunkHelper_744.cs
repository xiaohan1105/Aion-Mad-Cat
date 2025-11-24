using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkHelper_744 : ChunkHelper
    {
        public override void Read(BinaryReader b)
        {
            base.Read(b);

            HelperType = (HelperTypeEnum)b.ReadUInt32();
            Pos.X = b.ReadSingle();
            Pos.Y = b.ReadSingle();
            Pos.Z = b.ReadSingle();
        }
    }
}
