using MathCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace NavEngineCore.NavMesh
{
    public unsafe struct NavMeshBuildInput
    {
        public NavMeshTileBounds TileBounds;

        public Vector3F* Vertices;
        public int VerticesLength;

        public int* Indices;
        public int IndicesLength;

        public byte* Areas;
        public int AreasLength;
    }
}
