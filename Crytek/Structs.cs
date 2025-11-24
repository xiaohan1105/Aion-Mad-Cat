using MathCore;
using System.IO;

namespace Crytek
{
    public struct RangeEntity
    {
        public string Name { get; set; }
        public int Start { get; set; }
        public int End { get; set; }
    }
    public struct VertexWeight
    {
        public uint NumBoneLinks;
        public BoneLink[] BoneLinks;
    }
    public struct BoneLink
    {
        public int BoneID;
        public Vector3F Offset;
        public float Blending;
        public static BoneLink Read(BinaryReader b)
        {
            return new BoneLink
            {
                BoneID = b.ReadInt32(),
                Offset = Vector3F.Read(b),
                Blending = b.ReadSingle()
            };
        }
    }
    public struct IRGB
    {
        public byte r; // red
        public byte g; // green
        public byte b; // blue

        public static IRGB Read(BinaryReader b)
        {
            return new IRGB
            {
                r = b.ReadByte(),
                g = b.ReadByte(),
                b = b.ReadByte()
            };
        }
    }
    public struct IRGBA
    {
        public byte r; // red
        public byte g; // green
        public byte b; // blue
        public byte a; // alpha
        public static IRGBA Read(BinaryReader b)
        {
            return new IRGBA
            {
                r = b.ReadByte(),
                g = b.ReadByte(),
                b = b.ReadByte(),
                a = b.ReadByte()
            };
        }
    }
    public struct BoneEntity
    {
        public int BoneId;                 //" type="int">Bone identifier.</add>
        public int ParentId;               //" type="int">Parent identifier.</add>
        public uint NumChildren;            //" type="uint" />
        public uint BoneNameCRC32;         //" type="uint">CRC32 of bone name as listed in the BoneNameListChunk.  In Python this can be calculated using zlib.crc32(name)</add>
        public string Properties;            //" type="String32" />
        public BonePhysics Physics;            //" type="BonePhysics" />
    }

    public struct BonePhysics           // 26 total words = 104 total bytes
    {
        public int GeometryRef;                //" type="Ref" template="BoneMeshChunk">Geometry of a separate mesh for this bone.</add>
                                              //<!-- joint parameters -->
        public int[] Unks;
        public uint Flags;                   //" type="uint" />
        public Vector3F Min;                   //" type="Vector3" />
        public Vector3F Max;                   //" type="Vector3" />
        public Vector3F SpringAngle;          //" type="Vector3" />
        public Vector3F SpringTension;        //" type="Vector3" />
        public Vector3F Damping;               //" type="Vector3" />
        public Matrix3F FrameMatrix;        //" type="Matrix33" />
    }
    public struct Key
    {
        public int Time; // Time in ticks
        public Vector3F AbsPos; // absolute position
        public Vector3F RelPos; // relative position
        public QuaternionD RelQuat; //Relative Quaternion if ARG==1?
        public Vector3F Unknown1; // If ARG==6 or 10?
        public double[] Unknown2; // If ARG==9?  array length = 2
    }
}
