using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Skills.Enums;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Skills.Templates
{
    public class SkillLearnTemplate : ITemplate
    {
        //技能id
        [XmlElement("id")]
        public int Id { get; set; }
        //技能名称
        [XmlElement("name")]
        public string Name { get; set; }
        //技能阵营
        [XmlElement("race")]
        public Race Race;
         //技能职业
        [XmlElement("class")]
        public PlayerClass Class;
        //pc等级
        [XmlElement("pc_level")]
        public byte CharLevel;
        //技能
        [XmlElement("skill")]
        public string SkillName;
        //技能等级
        [XmlElement("skill_level")]
        public byte SkillLevel;
        //是否自动学习
        [XmlElement("autolearn")]
        public bool AutoLearn = false;
        
        [XmlElement("stigma_display")]
        public byte StigmaDisplay;//0 => not stigma, 1 => normal stigma, 2 => great stigma, 3 => major stigma, 4 => vision stigma

        
        public PlayerSkillType PlayerSkillType;
        public byte StackLevel;
        
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            SkillName = Utility.Normalize(SkillName);
            switch (StigmaDisplay)
            {
                case 1:
                case 2:
                case 3:
                    PlayerSkillType = PlayerSkillType.Stigma;
                    break;
                case 4:
                    PlayerSkillType = PlayerSkillType.Vision;
                    break;
                default:
                    PlayerSkillType = PlayerSkillType.Normal;
                    break;
            }
        }
    }
}
