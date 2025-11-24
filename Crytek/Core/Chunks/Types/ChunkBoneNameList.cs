using System.Collections.Generic;

namespace Crytek.Core.Chunks.Types
{
    public abstract class ChunkBoneNameList : Chunk
    {
        public int NumEntities;
        public string[] BoneNames;

        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Number of Targets: {NumEntities}";
        }
    }
}
