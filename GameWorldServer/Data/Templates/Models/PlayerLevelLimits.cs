using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("pc_lv_limits")]
    public class PlayerLevelLimits : ITemplateFile<PlayerLvLimit>
    {
        [XmlElement("level_limit")]
        public List<PlayerLvLimit> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class PlayerLevelLimitSet : DataSet<PlayerLvLimit>
    {
        Dictionary<short, PlayerLvLimit> m_playerLvLimitsByLvl = new Dictionary<short, PlayerLvLimit>();

        protected override void InitData(ITemplateFile<PlayerLvLimit> templateFile)
        {
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                if (!m_playerLvLimitsByLvl.ContainsKey(GetMask(template.LevelLimit, template.Race)))
                    m_playerLvLimitsByLvl.Add(GetMask(template.LevelLimit, template.Race), template);
            }
        }
        public PlayerLvLimit GetLimit(byte lvl, Race race)
        {
            return m_playerLvLimitsByLvl.ContainsKey(GetMask(lvl, race)) ? m_playerLvLimitsByLvl[GetMask(lvl, race)] : null;
        }
        protected short GetMask(byte lvl, Race race) => (short)((lvl << 8) | ((byte)race));
    }
}
