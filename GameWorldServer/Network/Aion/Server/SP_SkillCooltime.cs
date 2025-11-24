using Common.Network.Packets.Aion;
using System;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SkillCooltime : ServerPacket
    {
        #region Variables
        bool m_login;
        #endregion
        public SP_SkillCooltime(bool login = false)
        {
            m_login = login;
        }
        public override void WritePacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            var skills = player.SkillList.Delaies;
            WriteShort(skills.Count());
            WriteBool(m_login);
            int left;
            foreach (var skill in skills)
            {
                left = (skill.Cooltime - DateTime.Now).Seconds;
                WriteUShort(skill.Id);
                WriteInt(left > 0 ? left : 0);
                WriteInt(skill.Template.DelayTime / 100);
            }
        }
    }
}
