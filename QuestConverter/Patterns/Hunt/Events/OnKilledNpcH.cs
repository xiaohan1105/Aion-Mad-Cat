using QuestConverter.Patterns;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Hunt.Events
{
    public class OnKilledNpcH
    {
        [XmlElement("kill_npcs_group")]
        public List<KillNpcsGroup> KillNpcsGroups;
    }
    public class KillNpcsGroup
    {
        [XmlAttribute("section")]
        public byte Section;
        [XmlAttribute("num")]
        public short Number;
        [XmlElement("kill_npc")]
        public string[] KillNpcs;
    }
}
