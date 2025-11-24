using Crytek.Core;
using Crytek.Core.Chunks;
using Crytek.Core.Chunks.Types;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Crytek
{
    public partial class CryEngine
    {
        private const string invalidExtensionErrorMessage = "Warning: Unsupported file extension - please use a cga, cgf, chr or skin file.";

        private static readonly HashSet<string> validExtensions = new HashSet<string>
        {
            ".cgf",
            ".cga",
            ".chr",
            ".skin",
            ".anim"
        };
        public List<Model> Models { get; internal set; } = new List<Model>();
        public ChunkNode RootNode { get; internal set; }
        public string InputFile { get; internal set; }
        public List<Chunk> Chunks
        {
            get
            {
                if (_chunks == null)
                {
                    _chunks = Models.SelectMany(m => m.ChunkMap.Values).ToList();
                }

                return _chunks;
            }
        }
        public Dictionary<string, ChunkNode> NodeMap  // Cannot use the Node name for the key.  Across a couple files, you may have multiple nodes with same name.
        {
            get
            {
                if (_nodeMap == null)
                {
                    _nodeMap = new Dictionary<string, ChunkNode>(StringComparer.InvariantCultureIgnoreCase) { };

                    ChunkNode rootNode = null;

                    //Console.WriteLine("Mapping Nodes");

                    foreach (Model model in Models)
                    {
                        model.RootNode = rootNode = rootNode ?? model.RootNode;  // Each model will have it's own rootnode.

                        foreach (ChunkNode node in model.ChunkMap.Values.Where(c => c.ChunkType == ChunkTypeEnum.Node).Select(c => c as ChunkNode))
                        {
                            // Preserve existing parents
                            if (_nodeMap.ContainsKey(node.Name))
                            {
                                ChunkNode parentNode = _nodeMap[node.Name].ParentNode;

                                if (parentNode != null)
                                    parentNode = _nodeMap[parentNode.Name];

                                node.ParentNode = parentNode;
                            }

                            _nodeMap[node.Name] = node;    // TODO:  fix this.  The node name can conflict.
                        }
                    }
                }

                return _nodeMap;
            }
        }

        private List<Chunk> _chunks;
        private Dictionary<string, ChunkNode> _nodeMap;

        public CryEngine(string fileName)
        {
            InputFile = fileName;

            FileInfo inputFile = new FileInfo(fileName);
            List<FileInfo> inputFiles = new List<FileInfo> { inputFile };

            // Validate file extension - handles .cgam / skinm
            if (!validExtensions.Contains(inputFile.Extension))
            {
                //Console.WriteLine(invalidExtensionErrorMessage);
                throw new FileLoadException(invalidExtensionErrorMessage, fileName);
            }

            #region m-File Auto-Detection
            FileInfo mFile = new FileInfo(Path.ChangeExtension(fileName, string.Format("{0}m", inputFile.Extension)));

            if (mFile.Exists)
            {
                Console.WriteLine("Found geometry file {0}", mFile.Name);
                inputFiles.Add(mFile);
            }
            #endregion

            Models = new List<Model>();

            foreach (var file in inputFiles)
            {
                // Each file (.cga and .cgam if applicable) will have its own RootNode.  This can cause problems.  .cga files with a .cgam files won't have geometry for the one root node.
                Model model = Model.FromFile(file.FullName);
                if (RootNode == null)
                    RootNode = model.RootNode;  // This makes the assumption that we read the .cga file before the .cgam file.
                Models.Add(model);
            }
        }
        public CryEngine(Stream stream)
        {
            Model model = Model.FromStream(stream);
            if (RootNode == null)
                RootNode = model.RootNode;  // This makes the assumption that we read the .cga file before the .cgam file.
            Models.Add(model);
        }
    }
}