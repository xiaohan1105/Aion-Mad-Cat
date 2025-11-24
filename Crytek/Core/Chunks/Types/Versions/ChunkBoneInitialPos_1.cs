using MathCore;
using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkBoneInitialPos_1 : ChunkBoneInitialPos
    {
        public override void Read(BinaryReader b)
        {
            base.Read(b);
            MeshId = b.ReadInt32();
            NumBones = b.ReadInt32();
            InitMatrices = new Matrix4F[NumBones];
            for (int i = 0; i < NumBones; i++)
            {
                InitMatrices[i] = new Matrix4F()
                {
                    M11 = b.ReadSingle(),
                    M21 = b.ReadSingle(),
                    M31 = b.ReadSingle(),
                    M41 = 0,

                    M12 = b.ReadSingle(),
                    M22 = b.ReadSingle(),
                    M32 = b.ReadSingle(),
                    M42 = 0,

                    M13 = b.ReadSingle(),
                    M23 = b.ReadSingle(),
                    M33 = b.ReadSingle(),
                    M43 = 0,

                    M14 = b.ReadSingle(),
                    M24 = b.ReadSingle(),
                    M34 = b.ReadSingle(),
                    M44 = 1f
                };
            }
        }
    }
}
