using Common.Network.Packets.Aion;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using MathCore;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SkillCast : ClientPacket
    {
        ushort m_skillId;
        short m_hitTime;
        byte m_skillLevel, m_targetType;
        uint m_targetObjectId;
        Vector3F m_targetLocation;
        public override void ReadProcessPacket()
        {
            m_skillId = ReadUShort();
            m_skillLevel = ReadByte();
            m_targetType = ReadByte();

            switch (m_targetType)
            {
                case 0:
                case 3:
                case 4:
                case 87:
                    m_targetObjectId = ReadUInt();
                    break;
                case 1:
                    m_targetLocation = ReadCoordinates();
                    break;
                case 2:
                    m_targetLocation = ReadCoordinates();
                    ReadBytes(4 * 8);
                    break;
                default:
                    break;
            }

            m_hitTime = ReadShort();
            ReadInt();
        }

        public override void RunProcessPacket()
        {
            PlayerObject player = Connection.AionConnection().Player;
            player.PlayerController.UseSkill(m_targetObjectId, m_skillId, m_skillLevel, m_targetType, m_targetLocation, m_hitTime);
        }
    }
}
