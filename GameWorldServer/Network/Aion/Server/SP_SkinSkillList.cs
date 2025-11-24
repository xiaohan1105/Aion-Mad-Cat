using Common.Network.Packets.Aion;
using GameWorldServer.Model.Skills;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SkinSkillList : ServerPacket
    {
        #region Variables
        bool m_login;
        ICollection<PlayerSkinSkill> m_skins;
        #endregion
        public static SP_SkinSkillList CreateLogin(ICollection<PlayerSkinSkill> skins) => new SP_SkinSkillList() { m_login = true, m_skins = skins };
        public static SP_SkinSkillList CreateUpdates(ICollection<PlayerSkinSkill> skins) => new SP_SkinSkillList() { m_skins = skins };
        public override void WritePacket()
        {
            WriteBool(m_login);
            WriteShort(m_skins.Count);
            foreach (var skin in m_skins)
            {
                WriteShort(skin.Id);
                WriteInt(skin.RemainingTime);//TODO Check -1
                WriteBool(skin.Active);
            }
        }
    }
}
