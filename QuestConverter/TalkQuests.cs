using QuestConverter.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("quest_simpletalks")]
    public class TalkQuests
    {
        [XmlElement("id")]
        public List<SimpleTalk> SimpleTalks;
    }
}
