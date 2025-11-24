using Crytek.Models;

namespace Crytek.Core.Chunks.Types
{
    public abstract class ChunkMesh : Chunk      //  cccc0000:  Object that points to the datastream chunk.
    {
        public GeometryInfo Geometry;
        protected bool HasVertexWeights; // for 744
        protected bool HasVertexColors; // 744
        protected byte Reserved1;  // padding byte, 744
        protected byte Reserved2;  // padding byte, 744
        protected uint NumVertexes; // 
        protected uint NumFace;  // Number of indices (each triangle has 3 indices, so this is the number of triangles times 3).
        protected uint NumUVs; // 744
        protected int VertAnims; // 744.  not implemented

        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Version: {Version}";
        }
    }
}
