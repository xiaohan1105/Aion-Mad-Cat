using System;

namespace NavEngineCore.Detour
{
    [Serializable]
    public struct DtCrowdAgentsResult
    {
        public IntPtr Agents;
        public int AgentCount;
    }
}
