using QuestConverter.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("quest_simplehunts")]
    public class HuntQuests
    {
        [XmlElement("id")]
        public List<SimpleHunt> SimpleHunts;
    }
}
