using System.IO;

namespace Crytek.Core.Chunks.Types
{
    public abstract class ChunkBoneMesh : ChunkMesh
    {
        protected ChunkBoneMesh() : base()
        {

        }

        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Version: {Version}";
        }
    }
}
