using MathCore;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Crytek.Core.Chunks.Types
{
    public abstract class ChunkNode : Chunk          // cccc000b:   Node
    {
        #region Chunk Properties

        /// <summary> Chunk Name (String[64]) </summary>
        public string Name { get; internal set; }
        /// <summary> Mesh or Helper Object ID </summary>
        public int ObjectNodeID { get; internal set; }
        /// <summary> Node parent.  if 0xFFFFFFFF, it's the top node. </summary>
        public int ParentNodeID { get; internal set; }  // Parent nodeID
        public int _NumChildren { get; internal set; }
        /// <summary> Material ID for this chunk </summary>
        public int MatID { get; internal set; }
        public bool IsGroupHead { get; internal set; }
        public bool IsGroupMember { get; internal set; }
        /// <summary> Transformation Matrix </summary>
        public Matrix4F Transform { get; internal set; }
        /// <summary> Position vector of Transform </summary>
        public Vector3F Pos { get; internal set; }
        /// <summary> Rotation component of Transform </summary>
        public QuaternionF Rot { get; internal set; }
        /// <summary> Scalar component of Transform </summary>
        public Vector3F Scale { get; internal set; }
        /// <summary> Position Controller ID - Obsolete </summary>
        public int PosCtrlID { get; internal set; }
        /// <summary> Rotation Controller ID - Obsolete </summary>
        public int RotCtrlID { get; internal set; }
        /// <summary> Scalar Controller ID - Obsolete </summary>
        public int SclCtrlID { get; internal set; }
        /// <summary> Appears to be a Blob of properties, separated by new lines </summary>
        public string Properties { get; internal set; }

        #endregion

        #region Calculated Properties

        private ChunkNode _parentNode;

        public ChunkNode ParentNode
        {
            get
            {
                // Turns out chunk IDs are ints, not uints.  ~0 is shorthand for -1, or 0xFFFFFFFF in the uint world.
                if (ParentNodeID == ~0)  // aka 0xFFFFFFFF
                    return null;

                if (_parentNode == null)
                {
                    if (_model.ChunkMap.ContainsKey(ParentNodeID))
                        _parentNode = _model.ChunkMap[ParentNodeID] as ChunkNode;
                    else
                        _parentNode = _model.RootNode;
                }

                return _parentNode;
            }
            set
            {
                ParentNodeID = value == null ? ~0 : value.ID;
                _parentNode = value;
            }
        }

        private Chunk _objectChunk;
        public Chunk ObjectChunk
        {
            get
            {
                if (_objectChunk == null && _model.ChunkMap.ContainsKey(ObjectNodeID))
                {
                    _objectChunk = _model.ChunkMap[ObjectNodeID];
                }

                return _objectChunk;
            }
            set { _objectChunk = value; }
        }

        private ChunkMtl _materialChunk;
        public ChunkMtl MaterialChunk
        {
            get
            {
                if (_materialChunk == null && _model.ChunkMap.ContainsKey(MatID))
                {
                    _materialChunk = _model.ChunkMap[MatID] as ChunkMtl;
                }

                return _materialChunk;
            }
            set { _materialChunk = value; }
        }

        public Matrix4F TransformSoFar
        {
            get
            {
                if (ParentNode != null)
                {
                    Matrix4F matrix = Transform * ParentNode.TransformSoFar;
                    if (ParentNode.ObjectChunk.ChunkType == ChunkTypeEnum.Helper)
                    {
                        matrix.M14 = PosSoFar.X;
                        matrix.M24 = PosSoFar.Y;
                        matrix.M34 = PosSoFar.Z;
                    }
                    return matrix;
                }
                else
                {
                    return Transform;
                }
            }
        }

        public QuaternionF RotSoFar
        {
            get
            {
                if (ParentNode != null)
                {
                    return Rot * ParentNode.RotSoFar;
                }
                else
                {
                    return _model.RootNode.Rot;
                }
            }
        }
        public Vector3F ScaleSoFar
        {
            get
            {
                if (ParentNode != null)
                {
                    return Scale * ParentNode.ScaleSoFar;
                }
                else
                {
                    return _model.RootNode.Scale;
                }
            }
        }
        public Vector3F PosSoFar
        {
            get
            {
                if (ParentNode != null)
                {
                    return Pos + ParentNode.PosSoFar;
                }
                else
                {
                    return _model.RootNode.Pos;
                }
            }
        }

        public List<ChunkNode> AllChildNodes
        {
            get
            {
                if (_NumChildren == 0)
                {
                    return new List<ChunkNode>();
                }
                else
                {
                    return _model.NodeMap.Values.Where(a => a.ParentNodeID == ID).ToList();
                }
            }
        }

        #endregion

        /// <summary>
        /// Gets the transform of the vertex.  This will be both the rotation and translation of this vertex, plus all the parents.
        /// The transform matrix is a 4x4 matrix.  Vector3 is a 3x1.  We need to convert vector3 to vector4, multiply the matrix, then convert back to vector3.
        /// </summary>
        /// <param name="transform"></param>
        /// <returns></returns>
        public Vector3F GetTransform(Vector3F vector)
        {
            return TransformSoFar * vector;
        }
        public override void Read(BinaryReader b)
        {
            base.Read(b);

            // Read the Name string
            Name = b.ReadFString(64);
            ObjectNodeID = b.ReadInt32(); // Object reference ID
            ParentNodeID = b.ReadInt32();
            _NumChildren = b.ReadInt32();
            MatID = b.ReadInt32();  // Material ID
            IsGroupHead = b.ReadByte() == 1;
            IsGroupMember = b.ReadByte() == 1;
            short unk = b.ReadInt16();

            // Read the 4x4 transform matrix.
            Transform = new Matrix4F
            {
                M11 = b.ReadSingle(),
                M21 = b.ReadSingle(),
                M31 = b.ReadSingle(),
                M41 = b.ReadSingle(),

                M12 = b.ReadSingle(),
                M22 = b.ReadSingle(),
                M32 = b.ReadSingle(),
                M42 = b.ReadSingle(),

                M13 = b.ReadSingle(),
                M23 = b.ReadSingle(),
                M33 = b.ReadSingle(),
                M43 = b.ReadSingle(),

                M14 = b.ReadSingle(),
                M24 = b.ReadSingle(),
                M34 = b.ReadSingle(),
                M44 = b.ReadSingle(),
            };

            // Read the position Pos Vector3
            Pos = new Vector3F
            {
                X = b.ReadSingle(),
                Y = b.ReadSingle(),
                Z = b.ReadSingle(),
            };

            // Read the rotation Rot Quad
            Rot = new QuaternionF
            {
                X = b.ReadSingle(),
                Y = b.ReadSingle(),
                Z = b.ReadSingle(),
                W = b.ReadSingle()
            };

            // Read the Scale Vector 3
            Scale = new Vector3F
            {
                X = b.ReadSingle(),
                Y = b.ReadSingle(),
                Z = b.ReadSingle(),
            };

            // read the controller pos/rot/scale
            PosCtrlID = b.ReadInt32();
            RotCtrlID = b.ReadInt32();
            SclCtrlID = b.ReadInt32();

            Properties = b.ReadPString();
            // Good enough for now.
        }

        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Version: {Version}, Name: {Name}, Object Node ID: {ObjectNodeID:X}, Parent Node ID: {ParentNodeID:X}, Material ID: {MatID:X}";
        }
    }
}
