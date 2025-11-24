using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Party;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PartyInfo : ServerPacket
    {
        #region Variables
        protected PlayerParty m_party;
        #endregion
        public SP_PartyInfo(PlayerParty party)
        {
            m_party = party;
        }
        public override void WritePacket()
        {
            WriteUInt(m_party.TeamId);
            WriteUInt(m_party.Leader.ObjectId);
            WriteInt(m_party.Leader.WorldPosition.WorldId);

            //party rules
            WriteInt((int)m_party.LootTeamRules.RuleType);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt((int)m_party.LootTeamRules.Distribution);

            WriteByte(0);

            WriteInt(m_party.TeamType.GetId());
            WriteInt(m_party.TeamType.GetSubId());

            WriteInt(0);//Message id
            WriteString(string.Empty);//message
        }
    }
}
