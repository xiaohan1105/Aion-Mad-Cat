using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Static;
using GameWorldServer.Model.AionObject.VisibleObjects.Static.Door;
using MathCore;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Emotion : ServerPacket
    {
        ACreatureObject m_creature;
        AStaticObject m_staticObject;
        EmotionType m_type;
        MotionType m_motionType;
        int m_value;
        uint m_targetObjectId;
        float m_x, m_y, m_z;
        byte m_heading;
        public SP_Emotion(AStaticObject door, EmotionType type)
        {
            m_staticObject = door;
            m_type = type;
        }
        public SP_Emotion(PlayerObject player, EmotionType type, int value)
        {
            m_creature = player;
            m_type = type;
            m_value = value;
        }

        public SP_Emotion(ACreatureObject creature, MotionType socialEmotion)
        {
            m_creature = creature;
            m_motionType = socialEmotion;
            m_type = EmotionType.SocialEmote;
        }

        public SP_Emotion(ACreatureObject creature, EmotionType type, MotionType motion = MotionType.None, uint targetObjectId = 0)
        {
            m_creature = creature;
            m_type = type;
            m_motionType = motion;
            m_targetObjectId = targetObjectId;
        }

        public SP_Emotion(PlayerObject player, EmotionType type, MotionType motion, uint targetObjectId, Vector3F pos, byte heading) : this(player, type, motion, targetObjectId, pos.X, pos.Y, pos.Z, heading)
        {
            
        }

        public SP_Emotion(PlayerObject player, EmotionType type, MotionType motion, uint targetObjectId, float x, float y, float z, byte heading)
        {
            m_creature = player;
            m_type = type;
            m_motionType = motion;
            m_targetObjectId = targetObjectId;
            m_x = x;
            m_y = y;
            m_z = z;
            m_heading = heading;
        }

        public override void WritePacket()
        {
            WriteUInt(m_creature?.ObjectId ?? (uint)m_staticObject.EditorId);
            WriteByte((byte)m_type);
            WriteShort(m_creature != null ? (short)m_creature.State : m_staticObject.State);
            WriteFloat(m_creature?.MoveController.MovementSpeed ?? 0f);
            switch (m_type)
            {
                case EmotionType.SocialEmote:
                    WriteUInt(m_targetObjectId);
                    WriteShort((short)m_motionType);
                    WriteBool(true);
                    break;
                case EmotionType.Fly:
                case EmotionType.Land:
                case EmotionType.SelectTarget:
                case EmotionType.Jump:
                case EmotionType.Sit:
                case EmotionType.Stand:
                case EmotionType.AttackMode:
                case EmotionType.AttackMode2:
                case EmotionType.RegularMode:
                case EmotionType.RegularMode2:
                case EmotionType.Walk:
                case EmotionType.Run:
                case EmotionType.Powershard_Enable:
                case EmotionType.Powershard_Disable:
                case EmotionType.ToyPetFeed_Start:
                case EmotionType.ToyPetFeed_End:
                case EmotionType.WindstreamBoost_Start:
                case EmotionType.WindstreamBoost_Stop:
                case EmotionType.Windstream_Stop:
                case EmotionType.Windstream_Exit:
                case EmotionType.OpenDoor:
                    WriteShort(9);//new state () 9 open door state
                    WriteInt(0);
                    break;
                case EmotionType.StartFlyBoostSpeed:
                    WriteUInt(m_targetObjectId);
                    WriteShort((short)m_motionType);
                    break;
                case EmotionType.Death:
                case EmotionType.Loot_Start:
                case EmotionType.Loot_End:
                case EmotionType.QuestLoot_Start:
                case EmotionType.QuestLoot_End:
                    WriteUInt(m_targetObjectId);
                    break;
                case EmotionType.Chair_Sit:
                case EmotionType.Chair_Up:
                    WriteFloat(m_x);
                    WriteFloat(m_y);
                    WriteFloat(m_z);
                    WriteByte(m_heading);
                    break;
                case EmotionType.Airline_Start:
                    WriteInt(m_value * 1000 + 1);
                    break;
                case EmotionType.Ride:
                case EmotionType.Ride_End:
                    if (m_value != 0)
                        WriteInt(m_value);//npcId
                    WriteShort(0);
                    WriteByte(0);
                    WriteInt(0x3F);
                    WriteInt(0x3F);
                    WriteByte(0x40);
                    break;
                default:
                    break;
            }
        }
    }
}
