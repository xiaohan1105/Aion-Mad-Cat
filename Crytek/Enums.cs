namespace Crytek
{
    public enum FileVersionEnum : uint
    {
        CryTek_3_4 = 0x744,
        CryTek_3_5 = 0x745,
        CryTek_3_6 = 0x746,
        CryTek_3_3 = 0x750
    }
    // Enums
    public enum FileTypeEnum : uint
    {
        GEOM = 0xFFFF0000,
        ANIM = 0xFFFF0001
    }  // complete
    public enum ChunkTypeEnum : uint    // complete
    {
        Any = 0x0,
        Mesh = 0xCCCC0000,
        Helper = 0xCCCC0001,
        VertAnim = 0xCCCC0002,
        BoneAnim = 0xCCCC0003,
        GeomNameList = 0xCCCC0004,
        BoneNameList = 0xCCCC0005,
        MtlList = 0xCCCC0006,
        MRM = 0xCCCC0007, //obsolete
        SceneProps = 0xCCCC0008,
        Light = 0xCCCC0009,
        PatchMesh = 0xCCCC000A,
        Node = 0xCCCC000B,
        Mtl = 0xCCCC000C,
        Controller = 0xCCCC000D,
        Timing = 0xCCCC000E,
        BoneMesh = 0xCCCC000F,
        BoneLightBinding = 0xCCCC0010,
        MeshMorphTarget = 0xCCCC0011,
        BoneInitialPos = 0xCCCC0012,
        SourceInfo = 0xCCCC0013,        // Describes the source from which the cgf was exported: source max file, machine and user.
        MtlName = 0xCCCC0014,           // provides Material name as used in the Material.xml file
        ExportFlags = 0xCCCC0015,       // Describes export information.
        DataStream = 0xCCCC0016,        // A data Stream
        MeshSubsets = 0xCCCC0017,       // Describes an array of mesh subsets
        MeshPhysicsData = 0xCCCC0018,   // Physicalized mesh data
        CompiledBones = 0xACDC0000,
        CompiledPhysicalBones = 0xACDC0001,
        CompiledMorphTargets = 0xACDC0002,
        CompiledPhysicalProxies = 0xACDC0003,
        CompiledIntFaces = 0xACDC0004,
        CompiledIntSkinVertices = 0xACDC0005,
        CompiledExt2IntMap = 0xACDC0006,
        BreakablePhysics = 0xACDC0007,
        FaceMap = 0xAAFC0000,           // unknown chunk
        SpeedInfo = 0xAAFC0002,         // Speed and distnace info
        FootPlantInfo = 0xAAFC0003,     // Footplant info
        BonesBoxes = 0xAAFC0004,        // unknown chunk
        FoliageInfo = 0xAAFC0005,       // unknown chunk
        // Star Citizen versions
        CompiledBonesSC = 0xCCCC1000,
        CompiledPhysicalBonesSC = 0xCCCC1001,
        CompiledMorphTargetsSC = 0xCCCC1002,
        CompiledPhysicalProxiesSC = 0xCCCC1003,
        CompiledIntFacesSC = 0xCCCC1004,
        CompiledIntSkinVerticesSC = 0xCCCC1005,
        CompiledExt2IntMapSC = 0xCCCC1006,
        UnknownSC1 = 0xCCCC2004,
        BoneBoxesSC = 0x08013004
    }
    public enum HelperTypeEnum : uint
    {
        POINT,
        DUMMY,
        XREF,
        CAMERA,
        GEOMETRY
    }
    public enum MtlType : uint
    {
        UNKNOWN = 0x00,
        STANDARD = 0x01,
        MULTI = 0x02,
        TWOSIDED = 0x03,
    }
    public enum MtlNameTypeEnum : uint
    {
        // It looks like there is a 0x04 type now as well, for mech parts.  Not sure what that is.
        // Also a 0x0B type now as well.
        Library = 0x01,
        MwoChild = 0x02,
        Single = 0x10,
        Child = 0x12,
        Unknown1 = 0x0B,        // Collision materials?  In MWO, these are the torsos, arms, legs from body/<mech>.mtl
        Unknown2 = 0x04
    }
    public enum MtlNamePhysicsType : uint //complete
    {
        NONE = 0xFFFFFFFF,
        DEFAULT = 0x00000000,
        NOCOLLIDE = 0x00000001,
        OBSTRUCT = 0x00000002,
        DEFAULTPROXY = 0x000000FF,  // this needs to be checked.  cgf.xml says 256; not sure if hex or dec
        UNKNOWN = 0x00001100,       // collision mesh?
    }
    public enum CtrlType : uint
    {
        NONE,
        CRYBONE,
        LINEAR1,
        LINEAR3,
        LINEARQ,
        BEZIER1,
        BEZIER3,
        BEZIERQ,
        TBC1,
        TBC3,
        TBCQ,
        BSPLINE2O,
        BSPLINE1O,
        BSPLINE2C,
        BSPLINE1C,
        CONST          // this was given a value of 11, which is the same as BSPLINE2o.
    }
    public enum PhysicsPrimitiveType : uint
    {
        CUBE = 0x00,
        POLYHEDRON = 0x1,
        CYLINDER = 0x5,
        UNKNOWN6 = 0x6   // nothing between 2-4, no idea what unknown is.
    }

    public enum TextureMappingType : uint
    {
        NORMAL,
        ENVIRONMENT,
        SCREENENVIRONMENT,
        CUBIC,
        AUTOCUBIC
    }

    public enum TextureMappingFlags : byte
    {
        NOMIPMAP = 0x01
    }

    public enum TextureMapTypeEnum
    {
        Unknown = 0,
        Diffuse,
        Bumpmap,
        Specular,
        Environment,
        Decal,
        SubSurface,
        Custom,
        Opacity,
        Detail,
        Heightmap,
        BlendDetail,
        Ambient,
        Cubemap,
        Reflection
    }

    public enum MtlFlag : int
    {
        Wire = 1,           // 1
        TwoSided = 1 << 1,       // 2
        Facemap = 1 << 2,        // 4
        Faceted = 1 << 3,        // 8
        Additive = 1 << 4,       // 16
        Substractive = 1 << 5,   // 32
        CryShader = 1 << 6,      // 64
        Physicalize = 1 << 7,    // 128
        AdditiveDecal = 1 << 8,  // 256
        UseGlossiness = 1 << 9   // 512
    }
    public enum StringSizeEnum
    {
        Int8 = 1,
        Int16 = 2,
        Int32 = 4,
    }
}
