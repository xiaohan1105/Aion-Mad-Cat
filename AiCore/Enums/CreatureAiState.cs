using System;
using System.Xml.Serialization;

namespace AiCore.Enums
{
    [Flags]
    public enum CreatureAiState
    {
        [XmlEnum("NPC_STATE_FLEE")]
        Flee = 1,
        [XmlEnum("NPC_STATE_IDLE")]
        Idle = 1 << 1,
        [XmlEnum("NPC_STATE_TALK")]
        Talk = 1 << 2,
        [XmlEnum("NPC_STATE_WALK")]
        Walking = 1 << 3,
        [XmlEnum("NPC_STATE_ATTACK")]
        Attack = 1 << 4,
        [XmlEnum("NPC_STATE_CAST")]
        Casting = 1 << 5,
        [XmlEnum("NPC_STATE_USE_SKILL")]
        UseSkill = 1 << 6,//TODO
        [XmlEnum("NPC_STATE_GOTO_WAYPOINT")]
        GotoWayPoint = 1 << 7,
        [XmlEnum("NPC_STATE_WAKE_UP")]
        WakeUp = 1 << 8,
        [XmlEnum("NPC_STATE_GOTO_POINT")]
        GotoPoint = 1 << 9,
        [XmlEnum("NPC_STATE_RANDOM_MOVE")]
        RandomMove = 1 << 10,
        [XmlEnum("NPC_STATE_DIED")]
        Died = 1 << 11
    }
}
