using Crytek.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Crytek.Core.Chunks.Types
{
    public abstract class ChunkMtl : Chunk  // cccc000C:  provides Material name as used in the .mtl file
    {
        /// <summary>
        /// Type of Material associated with this name
        /// </summary>
        public MtlType MatType => Material == null ? MtlType.UNKNOWN : Material.MatType;
        /// <summary>
        /// Name of the Material
        /// </summary>
        public string Name => Material == null ? "" : Material.Name;
        public List<int> ChildIDs { get; internal set; } = new List<int>();
        public List<ChunkMtl> ChildMaterials
        {
            get
            {
                if (NumChildren == 0)
                {
                    return new List<ChunkMtl>();
                }
                else
                {
                    var nodes = _model.ChunkMap.Values.Where(a => ChildIDs.Contains(a.ID)).ToList();
                    List<ChunkMtl> nodeMaterials = new List<ChunkMtl>();
                    foreach (var node in nodes)
                    {
                        nodeMaterials.Add(node as ChunkMtl);
                    }
                    return nodeMaterials;
                }
            }
        }
        public int NumChildren;

        public long Reserved1;
        public byte Reserved2;
        public byte Reserved3;
        public byte Reserved4;

        public Material Material;

        public override string ToString()
        {
            return $@"Chunk Type: {ChunkType}, ID: {ID:X}, Material Name: {Name}, Material Type: {MatType}";
        }
    }
}
