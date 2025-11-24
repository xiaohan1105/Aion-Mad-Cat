using MathCore;
using System;

namespace NavEngineCore.Detour
{
    [Serializable]
    public struct DtRaycastResult
    {
        public bool Hit;
        public Vector3F Position;
        public Vector3F Normal;
    }
}
