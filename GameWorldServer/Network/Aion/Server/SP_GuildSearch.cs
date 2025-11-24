using Common.Network.Packets.Aion;
using GameWorldServer.Model.Guilds;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GuildSearch : ServerPacket
    {
        #region Variables
        protected IEnumerable<Guild> m_guilds;
        #endregion
        public SP_GuildSearch(IEnumerable<Guild> guilds)
        {
            m_guilds = guilds;
        }
        public override void WritePacket()
        {
            WriteShort(-m_guilds.Count());

            foreach (var guild in m_guilds)
            {
                WriteUInt(guild.Id);
                WriteString(guild.Name);
                WriteString(guild.BrigadeGeneral.Name);
                WriteByte(guild.Level);
                WriteInt(guild.MembersCount);
                WriteString(guild.Description);
                WriteByte((byte)guild.JoinType);
                WriteUShort(guild.MinLvl);
            }
        }
    }
}
