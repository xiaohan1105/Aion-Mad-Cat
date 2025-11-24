using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Stats;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("player_absolute_stats")]
    public class PlayerCharacterStatData : ITemplateFile<PlayerCharacterStat>
    {
        [XmlElement("player_stats")]
        public List<PlayerCharacterStat> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var stats in Templates)
            {
                stats.PostDeserialize();
            }
        }
    }
    public class PlayerCharacterStat : ITemplate
    {
        [XmlAttribute("class")]
        public PlayerClass PlayerClass { get; set; }
        [XmlElement("levels")]
        public List<PlayerCharacterLevelStats> PlayerLevelStats { get; set; }
        public int Id => 0;
        public string Name => "";
        public void PostDeserialize()
        {
            foreach (var stat in PlayerLevelStats)
            {
                stat.PlayerClass = PlayerClass;
            }
        }
    }
    public class PlayerCharacterStatSet : DataSet<PlayerCharacterStat>
    {
        Dictionary<PlayerClass, PlayerCharacterStat> m_playerCharacterStatsByClass = new Dictionary<PlayerClass, PlayerCharacterStat>();

        protected override void InitData(ITemplateFile<PlayerCharacterStat> templateFile)
        {
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                if (!m_playerCharacterStatsByClass.ContainsKey(template.PlayerClass))
                    m_playerCharacterStatsByClass.Add(template.PlayerClass, template);
            }
        }
        public PlayerCharacterLevelStats GetPlayerCharacterStat(PlayerClass playerClass, byte level)
        {
            PlayerCharacterLevelStats result = m_playerCharacterStatsByClass[playerClass].PlayerLevelStats.Find(s => s.Level == level);
            if (result == null && playerClass.GetStarterClass() != PlayerClass.None) result = m_playerCharacterStatsByClass[playerClass.GetStarterClass()].PlayerLevelStats.Find(s => s.Level == level);
            return result;
        }
    }
    public class PlayerCharacterLevelStats : IStatOwner
    {
        [XmlIgnore]
        public PlayerClass PlayerClass { get; set; }
        [XmlAttribute("level")]
        public byte Level { get; set; }
        [XmlAttribute("max_hp")]
        public short MaxHealthPoint { get; set; }
        [XmlAttribute("max_mp")]
        public short MaxManaPoint { get; set; }
        [XmlAttribute("dodge")]
        public short Dodge { get; set; }
        [XmlAttribute("block")]
        public short Block { get; set; }
        [XmlAttribute("parry")]
        public short Parry { get; set; }
        [XmlAttribute("physical_attack")]
        public short PhysicalAttack { get; set; }
        [XmlAttribute("physical_accuracy")]
        public short PhysicalAccuracy { get; set; }
        [XmlAttribute("physical_critical")]
        public short PhysicalCritical { get; set; }
        [XmlAttribute("magical_accuracy")]
        public short MagicalAccuracy { get; set; }
        [XmlAttribute("magical_critical")]
        public short MagicalCritical { get; set; }
        [XmlAttribute("physical_critical_reduce_rate")]
        public short PhysicalCriticalReduceRate { get; set; }
        [XmlAttribute("magical_critical_reduce_rate")]
        public short MagicalCriticalReduceRate { get; set; }
        [XmlAttribute("strength")]
        public short Strength { get; set; }
        [XmlAttribute("vitality")]
        public short Vitality { get; set; }
        [XmlAttribute("agility")]
        public short Agility { get; set; }
        [XmlAttribute("dextelity")]
        public short Dextelity { get; set; }
        [XmlAttribute("knowledge")]
        public short Knowledge { get; set; }
        [XmlAttribute("will")]
        public short Will { get; set; }
    }
}
