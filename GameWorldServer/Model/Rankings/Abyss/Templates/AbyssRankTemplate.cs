using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Rankings.Abyss.Enums;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Rankings.Abyss.Templates
{
    public class AbyssRankTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Description;
        [XmlIgnore]
        public ClientStringTemplate DescriptionString { get; set; }
        [XmlElement("race")]
        public Race Race;
        [XmlElement("rank")]
        public AbyssRankType Rank;
        [XmlElement("drop_point")]
        public int DropPoint;
        [XmlElement("deathpenalty_point")]
        public int DeathpenaltyPoint;
        [XmlElement("give_max_per_user")]
        public int GiveMaxPerUser;
        [XmlElement("delay_time")]
        public int DelayTime;
        [XmlElement("get_max_from_all_user")]
        public int GetMaxFromAllUser;
        [XmlElement("get_max_reduce_amount")]
        public int GetMaxReduceAmount;
        [XmlElement("get_max_reduce_interval")]
        public int GetMaxReduceInterval;
        [XmlElement("notify_die")]
        public bool NotifyDie;
        [XmlElement("require_point")]
        public int RequirePoint;
        [XmlElement("require_point_gp")]
        public int RequirePointGp;
        [XmlElement("require_order")]
        public int RequireOrder;
        [XmlElement("daily_reduce_gp")]
        public int DailyReduceGp;
        [XmlArray("abyss_ranker_skills")]
        [XmlArrayItem("data")]
        public RankerSkill[] RankerSkills;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Description = Utility.Normalize(Description);
            DescriptionString = DataManager.Instance.Strings[Description];
            if (RankerSkills != null)
            {
                foreach (var skill in RankerSkills)
                {
                    skill.PostDeserialize();
                }
            }
        }
        public class RankerSkill
        {
            [XmlElement("ranker_skill")]
            public string Name;
            [XmlElement("ranker_skill_level")]
            public byte Level;
            public void PostDeserialize()
            {
                Name = Utility.Normalize(Name);
            }
        }
    }
}
