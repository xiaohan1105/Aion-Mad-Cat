using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Teams.Alliance;
using GameWorldServer.Model.AionObject.Teams.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AllianceInfo : ServerPacket
    {
        #region Variables
        protected PlayerAlliance m_alliance;
        #endregion
        public SP_AllianceInfo(PlayerAlliance alliance)
        {
            m_alliance = alliance;
        }
        public override void WritePacket()
        {
            WriteShort(m_alliance.PartyCount);
            WriteUInt(m_alliance.TeamId);
            WriteUInt(m_alliance.Leader.ObjectId);
            WriteInt(m_alliance.Leader.WorldPosition.WorldId);

            foreach (var captain in m_alliance.ViceCaptains)
            {
                WriteUInt(captain?.ObjectId ?? 0);
            }

            //party rules
            WriteInt((int)m_alliance.LootTeamRules.RuleType);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt((int)m_alliance.LootTeamRules.Distribution);

            WriteByte(0);

            WriteInt(m_alliance.TeamType.GetId());
            WriteInt(m_alliance.TeamType.GetSubId());

            WriteUInt(0);//league id

            int i = 0;
            foreach (var party in m_alliance.Parties)
            {
                WriteInt(i++);
                WriteUInt(party.TeamId);
            }

            WriteInt(0);//Message id
            WriteString(string.Empty);//message
            //TODO League
        }
    }
}
