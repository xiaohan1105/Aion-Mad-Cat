using MathCore;

namespace Crytek.Core.Chunks.Types
{
    public abstract class ChunkBoneInitialPos : Chunk
    {
        public int MeshId { get; set; }
        public int NumBones { get; set; }
        public Matrix4F[] InitMatrices { get; set; }
        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Version: {Version} MeshId: {MeshId}";
        }
    }
}
