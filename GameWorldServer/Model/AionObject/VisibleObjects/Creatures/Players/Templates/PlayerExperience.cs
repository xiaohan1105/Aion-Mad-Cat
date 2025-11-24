using Common.Models;
using GameWorldServer.Config.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    [XmlRoot("pcexps")]
    public class PlayerExperience : ITemplateFile<PlayerExpLevel>
    {
        [XmlElement("level")]
        public List<PlayerExpLevel> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {

        }
    }
    public class PlayerExpLevel : ITemplate
    {
        [XmlAttribute("level")]
        public byte Level;
        [XmlElement("exp_light")]
        public long ExpLight;
        [XmlElement("exp_dark")]
        public long ExpDark;
        [XmlElement("level_cp")]
        public short LevelCp;
        [XmlElement("level_up_cp")]
        public short LevelUpCp;
        [XmlElement("feverpoint_boost")]
        public long FeverpointBoost;
        [XmlElement("feverpoint_max")]
        public long FeverpointMax;

        public int Id => 0;
        public string Name => string.Empty;
    }
    public class PlayerExperienceSet : DataSet<PlayerExpLevel>
    {
        ConcurrentDictionary<byte, PlayerExpLevel> m_playerExpLevelsByLvl = new ConcurrentDictionary<byte, PlayerExpLevel>();
        public byte MaxLevel => (byte)(m_playerExpLevelsByLvl == null ? 0 : m_playerExpLevelsByLvl.Count + 1);
        protected override void InitData(ITemplateFile<PlayerExpLevel> templateFile)
        {
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                if (!m_playerExpLevelsByLvl.ContainsKey(template.Level))
                    m_playerExpLevelsByLvl.TryAdd(template.Level, template);
            }
        }
        public PlayerExpLevel GetLevelExp(byte level)
        {
            if (m_playerExpLevelsByLvl.ContainsKey(level)) return m_playerExpLevelsByLvl[level];
            return null;
        }

        public long GetLevelStartExp(byte level, Race race)
        {
            if (!m_playerExpLevelsByLvl.ContainsKey((byte)(level - 1))) return 0;
            switch (race)
            {
                case Race.PcLight:
                    return m_playerExpLevelsByLvl[(byte)(level - 1)].ExpLight;
                case Race.PcDark:
                    return m_playerExpLevelsByLvl[(byte)(level - 1)].ExpDark;
                default:
                    return 0;
            }
        }

        public long GetLevelMaxExp(byte level, Race race)
        {
            if (!m_playerExpLevelsByLvl.ContainsKey(level)) return 0;
            switch (race)
            {
                case Race.PcLight:
                    return m_playerExpLevelsByLvl[level].ExpLight;
                case Race.PcDark:
                    return m_playerExpLevelsByLvl[level].ExpDark;
                default:
                    return 0;
            }
        }

        public byte GetLevelFromExp(long exp, Race race)
        {
            byte level = 1;
            PlayerExpLevel template;
            for (byte i = (byte)m_playerExpLevelsByLvl.Count; i > 2; i--)
            {
                template = m_playerExpLevelsByLvl[i];
                if (exp >= (template == null ? 0 : race == Race.PcDark ? template.ExpDark : template.ExpLight))
                {
                    level = i;
                    break;
                }
            }
            if (GameConfig.Instance.MaxPlayerLvl <= level) return GameConfig.Instance.MaxPlayerLvl;
            return level;
        }
        
        public int GetCpPoint(long exp, Race race)
        {
            int count = 0;
            byte lvl = GetLevelFromExp(exp, race);
            PlayerExpLevel template;
            for (byte i = 2; i <= lvl; i++)
            {
                template = GetLevelExp(i);
                if (template == null) return 0;

                count += template.LevelCp;
                count += template.LevelUpCp;
            }
            var lvlExp = GetLevelMaxExp(lvl, race);
            var delta = GetCpLevelDelta(lvl, race);
            count = (int)(count + ((exp - lvlExp) / (delta == 0 ? 1 : delta)));
            return count;
        }
        public long GetCpLevelDelta(byte lvl, Race race)
        {
            var exp = GetLevelMaxExp(lvl, race);
            var nextTemplate = GetLevelExp((byte)(lvl + 1));

            var diff = (race == Race.PcDark ? (nextTemplate?.ExpDark ?? 0) : nextTemplate?.ExpLight ?? 0) - exp;

            if (diff <= 0)
                return 0;

            return nextTemplate.LevelCp == 0 ? 0 : diff / nextTemplate.LevelCp;
        }
    }
}
