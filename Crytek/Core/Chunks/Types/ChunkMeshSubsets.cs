using System.Collections.Generic;

namespace Crytek.Core.Chunks.Types
{
    public abstract class ChunkMeshSubsets : Chunk // cccc0017:  The different parts of a mesh.  Needed for obj exporting
    {
        public uint Flags; // probably the offset
        public uint NumMeshSubset; // number of mesh subsets

        // For bone ID meshes? Not sure where this is used yet.
        public uint NumberOfBoneIDs;
        public ushort[] BoneIDs;

        public Dictionary<string, float> Params;

        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Version: {Version}, Number of Mesh Subsets: {NumMeshSubset}";
        }
    }
}
