using MathCore;
using MathCore.Geometry3D.Bounding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Crytek.FileFormats.Level
{
    [Flags]
    public enum EventType : uint
    {
        NotEvent = 0,
        Chrismas = 1,
        Halloween = 2,
        Braxcafe = 3,
        Valentine = 4,
        OverseaMaid = 8,
    }
    public class BrushInfo
    {
        public int BrushInfoIndex { get; set; }
        public string Filename { get; set; }
        public BoundingBox3F BBox;
    }

    public class BrushEntry
    {
        public int EntryIdx { get; set; }
        public int MeshIdx { get; set; } // maps to brushInfoIndex
        public Matrix4F TransformMatrix;
        public EventType EventType;
    }

    public class BrushComplet
    {
        public string Filename;
        public Vector3F Position;
        public Matrix3F RotationMatrix;
        public EventType EventType;
    }
    public class BrushLst
    {
        public List<BrushInfo> BrushInfoList = new List<BrushInfo>();
        public List<BrushEntry> BrushEntries = new List<BrushEntry>();

        public List<BrushComplet> BrushCompletes = new List<BrushComplet>();
        public BrushLst(Stream s)
        {
            Load(new BinaryReader(s));
        }
        private void Load(BinaryReader br)
        {
            byte[] signature = new byte[3];
            br.Read(signature, 0, 3);
            if (signature[0] != 0x43 || signature[1] != 0x52 || signature[2] != 0x59) // CRY
                throw new IOException("Wrong signature");

            int dw1 = br.ReadInt32();

            int meshDataBlockSz = br.ReadInt32();

            if (meshDataBlockSz < 17 || meshDataBlockSz > 19)
            {
                //throw new InvalidOperationException("unexpected block size");
            }

            int titlesCount = br.ReadInt32();
            for (int i = 0; i < titlesCount; i++)
            {
                int nameLen = br.ReadInt32();
                byte[] nameBytes = new byte[nameLen - 4];
                br.Read(nameBytes, 0, nameLen - 4);
                // TODO Use these names somehow
            }

            // meshes info
            int meshInfoCount = br.ReadInt32();
            byte[] fileNameBytes = new byte[128];
            for (int i = 0; i < meshInfoCount; i++)
            {
                var info = new BrushInfo();
                info.BrushInfoIndex = i;

                int unk1 = br.ReadInt32(); // skip

                //			int dw1 = meshInputStream.readInt();

                br.Read(fileNameBytes, 0, 128);
                info.Filename = Encoding.UTF8.GetString(fileNameBytes).Trim().Trim('\0').ToLower().Replace('\\', '/');

                int unk2 = br.ReadInt32(); // skip - usually 1, sometimes 3

                info.BBox = new BoundingBox3F();
                info.BBox.Min = new Vector3F(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                info.BBox.Max = new Vector3F(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                BrushInfoList.Add(info);
            }

            // meshes data
            int meshDataCount = br.ReadInt32();
            for (int i = 0; i < meshDataCount; i++)
            {
                var meshData = new BrushEntry();
                meshData.EntryIdx = i;

                float unk1 = br.ReadSingle();//skip
                float unk2 = br.ReadSingle();//skip

                meshData.MeshIdx = br.ReadInt32();
                if (meshData.MeshIdx < 0 || meshData.MeshIdx >= BrushInfoList.Count)
                    throw new IndexOutOfRangeException();

                float unk3 = br.ReadSingle();//skip
                float unk4 = br.ReadSingle();//skip
                float unk5 = br.ReadSingle();//skip

                // Read the 4x4 transform matrix.
                meshData.TransformMatrix = new Matrix4F()
                {
                    M11 = br.ReadSingle(),
                    M12 = br.ReadSingle(),
                    M13 = br.ReadSingle(),
                    M14 = br.ReadSingle(),

                    M21 = br.ReadSingle(),
                    M22 = br.ReadSingle(),
                    M23 = br.ReadSingle(),
                    M24 = br.ReadSingle(),

                    M31 = br.ReadSingle(),
                    M32 = br.ReadSingle(),
                    M33 = br.ReadSingle(),
                    M34 = br.ReadSingle(),

                    M41 = br.ReadSingle(),
                    M42 = br.ReadSingle(),
                    M43 = br.ReadSingle(),
                    M44 = br.ReadSingle()
                };

                meshData.EventType = (EventType)br.ReadInt32();

                br.ReadInt32(); // always 3?
                if (meshDataBlockSz > 16)
                {
                    br.ReadInt32(); // 0 - unknown

                    br.ReadBytes(4 * (meshDataBlockSz - 17));
                }

                BrushEntries.Add(meshData);
            }
        }
    }
}
