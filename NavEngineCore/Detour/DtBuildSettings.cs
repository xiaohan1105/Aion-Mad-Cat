using MathCore;
using MathCore.Geometry3D.Bounding;
using System;

namespace NavEngineCore.Detour
{
    [Serializable]
    public struct DtBuildSettings
    {
        public BoundingBox3F BoundingBox;
        public float CellHeight;
        public float CellSize;
        public int TileSize;
        public Vector2I TilePosition;
        public int RegionMinArea;
        public int RegionMergeArea;
        public float EdgeMaxLen;
        public float EdgeMaxError;
        public float DetailSampleDist;
        public float DetailSampleMaxError;
        public float AgentHeight;
        public float AgentRadius;
        public float AgentMaxClimb;
        public float AgentMaxSlope;
    }
}
