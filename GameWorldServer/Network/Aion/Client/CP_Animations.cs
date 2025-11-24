using Common.Network.Packets.Aion;
using GameWorldServer.Model.Animations.Enums;
using GameWorldServer.Model.Animations.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Animations : ClientPacket
    {
        short m_animationId;
        AnimType m_type;
        public override void ReadProcessPacket()
        {
            byte unk = ReadByte();
            m_animationId = ReadShort();
            m_type = (AnimType)ReadByte();
        }
        public override void RunProcessPacket()
        {
            AnimationService.SetActiveAnimation(Connection.AionConnection().Player, m_animationId, m_type);
        }
    }
}
