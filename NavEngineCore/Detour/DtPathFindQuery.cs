using MathCore;
using System;

namespace NavEngineCore.Detour
{
    [Serializable]
    public struct DtPathFindQuery
    {
        public Vector3F Source;
        public Vector3F Target;
        public Vector3F FindNearestPolyExtent;
        public int MaxPathPoints;
    }
}
