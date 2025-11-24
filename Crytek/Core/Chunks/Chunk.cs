using Crytek.Core.Chunks.Types;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Crytek.Core.Chunks
{
    public abstract class Chunk : IBinaryChunk
    {
        private readonly static Dictionary<Type, Dictionary<uint, Func<dynamic>>> _chunkFactoryCache = new Dictionary<Type, Dictionary<uint, Func<dynamic>>> { };

        internal ChunkHeader _header;
        internal Model _model;
        /// <summary> Position of the start of the chunk </summary>
        public uint Offset { get; internal set; }
        /// <summary> The Type of the Chunk </summary>
        public ChunkTypeEnum ChunkType { get; internal set; }
        /// <summary> The Version of this Chunk </summary>
        internal uint Version;
        /// <summary> The ID of this Chunk </summary>
        internal int ID;
        /// <summary> The Size of this Chunk (in Bytes) </summary>
        internal uint Size;
        /// <summary> Size of the data in the chunk.  This is the chunk size, minus the header (if there is one) </summary>
        public uint DataSize { get; set; }

        internal Dictionary<long, byte> SkippedBytes = new Dictionary<long, byte> { };

        public static Chunk New(ChunkTypeEnum chunkType, uint version)
        {
            switch (chunkType)
            {
                case ChunkTypeEnum.SourceInfo:
                    return New<ChunkSourceInfo>(version);
                case ChunkTypeEnum.Timing:
                    return New<ChunkTimingFormat>(version);
                case ChunkTypeEnum.Mesh:
                    return New<ChunkMesh>(version);
                case ChunkTypeEnum.MeshSubsets:
                    return New<ChunkMeshSubsets>(version);
                case ChunkTypeEnum.Node:
                    return New<ChunkNode>(version);
                case ChunkTypeEnum.Helper:
                    return New<ChunkHelper>(version);
                case ChunkTypeEnum.Controller:
                    return New<ChunkController>(version);
                case ChunkTypeEnum.SceneProps:
                    return New<ChunkSceneProp>(version);
                case ChunkTypeEnum.BoneAnim:
                    return New<ChunkBoneAnim>(version);
                case ChunkTypeEnum.BoneNameList:
                    return New<ChunkBoneNameList>(version);
                case ChunkTypeEnum.BoneInitialPos:
                    return New<ChunkBoneInitialPos>(version);
                case ChunkTypeEnum.BoneMesh:
                    return New<ChunkBoneMesh>(version);
                case ChunkTypeEnum.Mtl:
                    return New<ChunkMtl>(version);
                case ChunkTypeEnum.MtlName:
                    return New<ChunkMtlName>(version);
                default:
                    return new ChunkUnknown();
            }
        }

        public static T New<T>(uint version) where T : Chunk
        {
            Dictionary<uint, Func<dynamic>> versionMap = null;
            Func<dynamic> factory = null;

            if (!_chunkFactoryCache.TryGetValue(typeof(T), out versionMap))
            {
                versionMap = new Dictionary<uint, Func<dynamic>> { };
                _chunkFactoryCache[typeof(T)] = versionMap;
            }

            if (!versionMap.TryGetValue(version, out factory))
            {
                string name = string.Format("{0}_{1:X}", typeof(T).Name, version);
                var targetType = (from type in Assembly.GetExecutingAssembly().GetTypes()
                                  where !type.IsAbstract
                                  where type.IsClass
                                  where !type.IsGenericType
                                  where typeof(T).IsAssignableFrom(type)
                                  where type.Name == string.Format("{0}_{1:X}", typeof(T).Name, version)
                                  select type).FirstOrDefault();

                if (targetType != null)
                {
                    factory = () => { return Activator.CreateInstance(targetType) as T; };
                }

                _chunkFactoryCache[typeof(T)][version] = factory;
            }

            if (factory != null)
            {
                return factory.Invoke() as T;
            }

            throw new NotSupportedException(string.Format("Version {0:X} of {1} is not supported", version, typeof(T).Name));
        }

        public void Load(Model model, ChunkHeader header)
        {
            _model = model;
            _header = header;
        }

        public virtual void Read(BinaryReader reader)
        {
            if (reader == null)
                throw new ArgumentNullException(nameof(reader));

            ChunkType = _header.ChunkType;
            Version = _header.Version;
            Offset = _header.Offset;
            ID = _header.ID;
            Size = _header.Size;
            DataSize = Size;          // For SC files, there is no header in chunks.  But need Datasize to calculate things.

            reader.BaseStream.Seek(_header.Offset, 0);

            // Star Citizen files don't have the type, version, offset and ID at the start of a chunk, so don't read them.
            if (ChunkType != ChunkTypeEnum.BoneNameList && ChunkType != ChunkTypeEnum.BoneInitialPos)
            {
                ChunkType = (ChunkTypeEnum)Enum.ToObject(typeof(ChunkTypeEnum), reader.ReadUInt32());
                Version = reader.ReadUInt32();
                Offset = reader.ReadUInt32();
                ID = reader.ReadInt32();
                DataSize = Size - 16;
            }

            if (Offset != _header.Offset || Size != _header.Size)
            {
                Console.WriteLine("Conflict in chunk definition");
                Console.WriteLine("{0:X}+{1:X}", _header.Offset, _header.Size);
                Console.WriteLine("{0:X}+{1:X}", Offset, Size);
            }
        }

        public virtual void Write(BinaryWriter writer)
        {
            throw new NotImplementedException();
        }

        public void SkipBytes(BinaryReader reader, long? bytesToSkip = null)
        {
            if (reader == null)
                return;

            if (reader.BaseStream.Position > Offset + Size && Size > 0)
                Console.WriteLine("Buffer Overflow in {2} 0x{0:X} ({1} bytes)", ID, reader.BaseStream.Position - Offset - Size, GetType().Name);

            if (reader.BaseStream.Length < Offset + Size)
                Console.WriteLine("Corrupt Headers in {1} 0x{0:X}", ID, GetType().Name);

            if (!bytesToSkip.HasValue)
                bytesToSkip = Size - Math.Max(reader.BaseStream.Position - Offset, 0);

            for (long i = 0; i < bytesToSkip; i++)
            {
                SkippedBytes[reader.BaseStream.Position - Offset] = reader.ReadByte();
            }
        }
    }
}
