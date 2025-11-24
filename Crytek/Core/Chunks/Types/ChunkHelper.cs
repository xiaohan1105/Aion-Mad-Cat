using MathCore;

namespace Crytek.Core.Chunks.Types
{
    /// <summary>
    /// Helper chunk.  This is the top level, then nodes, then mesh, then mesh subsets. CCCC0001  
    /// </summary>
    public abstract class ChunkHelper : Chunk
    {
        public string Name;
        public HelperTypeEnum HelperType;
        public Vector3F Pos;
        public Matrix4F Transform;

        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Version: {Version}";
        }
    }
}
