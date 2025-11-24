using System.IO;

namespace Crytek.Models
{
    public class TextureMap
    {
        public uint ID { get; set; }
        public uint VideoID { get; set; }
        public string Name { get; set; }
        public TextureMappingType Type { get; set; }
        public TextureMapTypeEnum MapType { get; set; }
        public TextureMappingFlags Flags { get; set; }
        public byte Amount { get; set; }
        public bool UTile { get; set; }
        public bool UMirror { get; set; }
        public bool VTile { get; set; }
        public bool VMirror { get; set; }
        public byte Reserved2 { get; set; }
        public int RefUpdate { get; set; }
        public int RefSize { get; set; }
        public float RefBlur { get; set; }
        public float UOffVal { get; set; }
        public float USclVal { get; set; }
        public float URotVal { get; set; }
        public float VOffVal { get; set; }
        public float VSclVal { get; set; }
        public float VRotVal { get; set; }
        public float WRotVal { get; set; }
        public int UOffCtrl { get; set; }
        public int USclCtrl { get; set; }
        public int URotCtrl { get; set; }
        public int VOffCtrl { get; set; }
        public int VSclCtrl { get; set; }
        public int VRotCtrl { get; set; }
        public int WRotCtrl { get; set; }
        public static TextureMap Read(BinaryReader b)
        {
            TextureMap result = new TextureMap
            {
                Name = b.ReadFString(128),
                Type = (TextureMappingType)b.ReadByte(),
                Flags = (TextureMappingFlags)b.ReadByte(),
                Amount = b.ReadByte()
            };

            b.BaseStream.Position += 32;

            result.UTile = b.ReadByte() == 1;
            result.UMirror = b.ReadByte() == 1;
            result.VTile = b.ReadByte() == 1;
            result.VMirror = b.ReadByte() == 1;
            result.Reserved2 = b.ReadByte();

            result.RefUpdate = b.ReadInt32();
            result.RefSize = b.ReadInt32();
            result.RefBlur = b.ReadSingle();

            result.UOffVal = b.ReadSingle();
            result.USclVal = b.ReadSingle();
            result.URotVal = b.ReadSingle();

            result.VOffVal = b.ReadSingle();
            result.VSclVal = b.ReadSingle();
            result.VRotVal = b.ReadSingle();

            result.WRotVal = b.ReadSingle();

            result.UOffCtrl = b.ReadInt32();
            result.USclCtrl = b.ReadInt32();
            result.URotCtrl = b.ReadInt32();

            result.VOffCtrl = b.ReadInt32();
            result.VSclCtrl = b.ReadInt32();
            result.VRotCtrl = b.ReadInt32();

            result.WRotCtrl = b.ReadInt32();

            return result;
        }
    }
}
