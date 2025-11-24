using Crytek.Core.Chunks;
using Crytek.Core.Chunks.Types;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Crytek.Core
{
    /// <summary>
    /// CryEngine cgf/cga/skin file handler
    /// 
    /// Structure:
    ///   HEADER        <- Provides information about the format of the file
    ///   CHUNKHEADER[] <- Provides information about locations of CHUNKs
    ///   CHUNK[]
    /// </summary>
    public class Model
    {
        #region Public Properties

        /// <summary>
        /// The Root of the loaded object
        /// </summary>
        public ChunkNode RootNode { get; internal set; }

        /// <summary>
        /// Collection of all loaded Chunks
        /// </summary>
        public List<ChunkHeader> ChunkHeaders { get; internal set; }

        /// <summary>
        /// Lookup Table for Chunks, indexed by ChunkID
        /// </summary>
        public Dictionary<int, Chunk> ChunkMap { get; internal set; }

        /// <summary>
        /// The name of the currently processed file
        /// </summary>
        public string FileName { get; internal set; }

        /// <summary>
        /// The File Signature - CryTek for 3.5 and lower. CrCh for 3.6 and higher
        /// </summary>
        public string FileSignature { get; internal set; }

        /// <summary>
        /// The type of file (geometry or animation)
        /// </summary>
        public FileTypeEnum FileType { get; internal set; }

        /// <summary>
        /// The version of the file
        /// </summary>
        public FileVersionEnum FileVersion { get; internal set; }

        /// <summary>
        /// Position of the Chunk Header table
        /// </summary>
        public int ChunkTableOffset { get; internal set; }

        public uint NumChunks { get; internal set; }

        private Dictionary<int, ChunkNode> nodeMap { get; set; }

        /// <summary>
        /// Node map for this model only.
        /// </summary>
        public Dictionary<int, ChunkNode> NodeMap      // This isn't right.  Nodes can have duplicate names.
        {
            get
            {
                if (nodeMap == null)
                {
                    nodeMap = new Dictionary<int, ChunkNode>() { };
                    ChunkNode rootNode = null;
                    RootNode = rootNode = rootNode ?? RootNode;  // Each model will have it's own rootnode.

                    foreach (ChunkNode node in ChunkMap.Values.Where(c => c.ChunkType == ChunkTypeEnum.Node).Select(c => c as ChunkNode))
                    {
                        // Preserve existing parents
                        if (nodeMap.ContainsKey(node.ID))
                        {
                            ChunkNode parentNode = nodeMap[node.ID].ParentNode;

                            if (parentNode != null)
                                parentNode = nodeMap[parentNode.ID];

                            node.ParentNode = parentNode;
                        }

                        nodeMap[node.ID] = node;
                    }
                }
                return nodeMap;
            }
        }

        #endregion

        #region Private Fields

        public List<ChunkHeader> _chunks = new List<ChunkHeader> { };

        #endregion

        #region Calculated Properties

        public int NodeCount { get { return ChunkMap.Values.Where(c => c.ChunkType == ChunkTypeEnum.Node).Count(); } }

        public int BoneCount { get { return ChunkMap.Values.Where(c => c.ChunkType == ChunkTypeEnum.CompiledBones).Count(); } }

        #endregion

        #region Constructor/s

        public Model()
        {
            ChunkMap = new Dictionary<int, Chunk> { };
            ChunkHeaders = new List<ChunkHeader> { };
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Load the specified file as a Model, and return it
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static Model FromFile(string fileName)
        {
            Model buffer = new Model();
            buffer.Load(fileName);
            return buffer;
        }
        public static Model FromStream(Stream stream)
        {
            Model buffer = new Model();
            buffer.Load(stream);
            return buffer;
        }

        public void Load(string fileName)
        {
            FileInfo inputFile = new FileInfo(fileName);

            //Console.Title = string.Format("Processing {0}...", inputFile.Name);

            FileName = inputFile.Name;

            if (!inputFile.Exists)
                throw new FileNotFoundException();
            Load(File.Open(fileName, FileMode.Open));
        }
        public void Load(Stream stream)
        {
            BinaryReader reader = new BinaryReader(stream);
            // Get the header.  This isn't essential for .cgam files, but we need this info to find the version and offset to the chunk table
            Read_FileHeader(reader);
            Read_ChunkHeaders(reader);
            Read_Chunks(reader);

            reader.Dispose();
        }
        #endregion

        private void Read_FileHeader(BinaryReader b)
        {
            b.BaseStream.Seek(0, 0);
            FileSignature = b.ReadFString(8);

            if (FileSignature == "NCAion")         // file signature v3.3-
            {
                FileType = (FileTypeEnum)b.ReadUInt32();
                FileVersion = (FileVersionEnum)b.ReadUInt32();
                ChunkTableOffset = b.ReadInt32() + 4;
                b.BaseStream.Seek(ChunkTableOffset - 4, SeekOrigin.Begin);
                NumChunks = b.ReadUInt32();       // number of Chunks in the chunk table
                return;
            }

            //throw new NotSupportedException(String.Format("Unsupported FileSignature {0}", this.FileSignature));
        }

        private void Read_ChunkHeaders(BinaryReader b)
        {
            // need to seek to the start of the table here.  foffset points to the start of the table
            b.BaseStream.Seek(ChunkTableOffset, SeekOrigin.Begin);

            for (int i = 0; i < NumChunks; i++)
            {
                ChunkHeader header = Chunk.New<ChunkHeader>((uint)FileVersion);
                header.Read(b);
                _chunks.Add(header);
            }
        }

        private void Read_Chunks(BinaryReader reader)
        {
            foreach (ChunkHeader chkHdr in _chunks)
            {
                ChunkMap[chkHdr.ID] = Chunk.New(chkHdr.ChunkType, chkHdr.Version);
                ChunkMap[chkHdr.ID].Load(this, chkHdr);
                ChunkMap[chkHdr.ID].Read(reader);

                // Ensure we read to end of structure
                ChunkMap[chkHdr.ID].SkipBytes(reader);

                // TODO: Change this to detect node with ~0 (0xFFFFFFFF) parent ID
                // Assume first node read in Model[0] is root node.  This may be bad if they aren't in order!
                if (chkHdr.ChunkType == ChunkTypeEnum.Node && RootNode == null)
                {
                    RootNode = ChunkMap[chkHdr.ID] as ChunkNode;
                }
            }
        }

        private void WriteChunkTable()
        {
            Console.WriteLine("*** Chunk Header Table***");
            Console.WriteLine("Chunk Type              Version   ID        Size      Offset    ");
            foreach (ChunkHeader chkHdr in _chunks)
            {
                Console.WriteLine("{0,-24:X}{1,-10:X}{2,-10:X}{3,-10:X}{4,-10:X}", chkHdr.ChunkType.ToString(), chkHdr.Version, chkHdr.ID, chkHdr.Size, chkHdr.Offset);
            }
            Console.WriteLine("*** Chunk Header Table***");
            Console.WriteLine("Chunk Type              Version   ID        Size      Offset    ");
            foreach (ChunkHeader chkHdr in _chunks)
            {
                Console.WriteLine("{0,-24:X}{1,-10:X}{2,-10:X}{3,-10:X}{4,-10:X}", chkHdr.ChunkType.ToString(), chkHdr.Version, chkHdr.ID, chkHdr.Size, chkHdr.Offset);
            }
        }
    }
}
