using MathCore;
using System;

namespace NavEngineCore.Detour
{
    [Serializable]
    public struct DtCrowdAgent
    {
        public int Active;
        public int Partial;
        public float DesiredSpeed;
        public Vector3F Position;
        public Vector3F Velocity;
    }
}
