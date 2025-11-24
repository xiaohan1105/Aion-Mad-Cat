using MathCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Crytek.FileFormats.Level
{
    public class ObjectEntry
    {
        public Vector3F Position;
        public int ObjectId;
        public float Scale;
        public int Heading;
    }
    public class ObjectsLst
    {
        public List<ObjectEntry> ObjectEntryList = new List<ObjectEntry>();
        public ObjectsLst(Stream s, int mapWidth)
        {
            Load(new BinaryReader(s), mapWidth);
        }
        private void Load(BinaryReader br, int mapWidth)
        {
            if (br.ReadInt32() != 0x10) throw new InvalidOperationException("objects.lst: expected 0x10 header");

            // TODO - this currently uses the unscaled size. the input to this function should probably
            // be pre-scaled with the unit size, and then this calc will become (65536 / mapWidth).
            float magic = 32768f / mapWidth;
            float magic2 = 65536f / mapWidth;
            float magic3 = 16384f / mapWidth;
            float magic4 = 8192f / mapWidth;
            //1536 => 32768
            while (br.BaseStream.Position < br.BaseStream.Length)
            {
                int xPos = br.ReadUInt16();
                int yPos = br.ReadUInt16();
                int zPos = br.ReadUInt16();
                int objectId = br.ReadByte();
                int unk123 = br.ReadByte(); // investigate... values 0 and 255. maybe 255 means no collision.
                float scale = br.ReadSingle();
                int heading = br.ReadInt32();

                var item = new ObjectEntry();
                Vector3F vector1 = new Vector3F(xPos, yPos, zPos) / magic4;
                Vector3F vector2 = new Vector3F(xPos, yPos, zPos) / magic3;
                Vector3F vector3 = new Vector3F(xPos, yPos, zPos) / magic;
                Vector3F vector4 = new Vector3F(xPos, yPos, zPos) / magic2;
                item.Position = new Vector3F(xPos, yPos, zPos) / magic;
                item.ObjectId = objectId;
                item.Scale = scale;
                item.Heading = heading * 360 / 255;

                ObjectEntryList.Add(item);
            }
        }
    }
}
