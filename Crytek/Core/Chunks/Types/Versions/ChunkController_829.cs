using System;
using System.IO;

namespace Crytek.Core.Chunks.Types.Versions
{
    public class ChunkController_829 : ChunkController
    {
        public override void Read(BinaryReader b)
        {
            base.Read(b);
            ControllerType = (CtrlType)Enum.ToObject(typeof(CtrlType), b.ReadUInt32());
            NumKeys = b.ReadUInt32();
            ControllerFlags = b.ReadUInt32();
            ControllerID = b.ReadUInt32();
            Keys = new Key[NumKeys];
            int unk = b.ReadInt32();
            for (int i = 0; i < NumKeys; i++)
            {
                Keys[i].AbsPos.X = b.ReadSingle();
                Keys[i].AbsPos.Y = b.ReadSingle();
                Keys[i].AbsPos.Z = b.ReadSingle();
                Keys[i].RelPos.X = b.ReadSingle();
                Keys[i].RelPos.Y = b.ReadSingle();
                Keys[i].RelPos.Z = b.ReadSingle();
            }
        }
    }
}
