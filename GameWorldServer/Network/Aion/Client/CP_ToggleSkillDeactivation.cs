using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ToggleSkillDeactivation : ClientPacket
    {
        ushort m_skillId;

        public override void ReadProcessPacket()
        {
            m_skillId = ReadUShort();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            player.EffectController.RemoveEffect(m_skillId);
        }
    }
}
