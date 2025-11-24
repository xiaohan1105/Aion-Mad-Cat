using MathCore;
using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkBoneAnim_290 : ChunkBoneAnim
    {
        public override void Read(BinaryReader b)
        {
            base.Read(b);
            NumBones = b.ReadUInt32();
            BoneEntitys = new BoneEntity[NumBones];
            BoneEntity entry;
            BonePhysics phy;
            //152 bytes TODO
            //for (int i = 0; i < NumBones; i++)
            //{
            //    entry = new BoneEntity();
            //    entry.BoneId = b.ReadInt32();//4
            //    entry.ParentId = b.ReadInt32();//4
            //    entry.NumChildren = b.ReadUInt32();//4
            //    entry.BoneNameCRC32 = b.ReadUInt32();//4 CryBone = <5451C55C>
            //    entry.Properties = b.ReadPString();//4
            //    phy = new BonePhysics();
            //    phy.Unks = new int[7];
            //    for (int j = 0; j < 7; j++)
            //    {
            //        phy.Unks[j] = b.ReadInt32();
            //    }
            //    phy.GeometryRef = b.ReadInt32();
            //    phy.Flags = b.ReadUInt32();
            //    phy.Min = Vector3F.Read(b);
            //    phy.Max = Vector3F.Read(b);
            //    phy.SpringAngle = Vector3F.Read(b);
            //    phy.SpringTension = Vector3F.Read(b);
            //    phy.Damping = Vector3F.Read(b);
            //    phy.FrameMatrix = Matrix3F.Read(b);
            //    entry.Physics = phy;
            //    BoneEntitys[i] = entry;
            //}
        }
    }
}
