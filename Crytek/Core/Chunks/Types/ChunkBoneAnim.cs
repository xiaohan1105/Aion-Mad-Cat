namespace Crytek.Core.Chunks.Types
{
    public abstract class ChunkBoneAnim : Chunk
    {
        public uint NumBones;
        public BoneEntity[] BoneEntitys;
        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Version: {Version}";
        }
    }
}
