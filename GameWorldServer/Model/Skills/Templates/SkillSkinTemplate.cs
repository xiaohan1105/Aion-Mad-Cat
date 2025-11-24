using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Skills.Templates
{
    public class SkillSkinTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("skill_group_name")]
        public string SkillGroupName;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            SkillGroupName = Utility.Normalize(SkillGroupName);
        }
    }
}
