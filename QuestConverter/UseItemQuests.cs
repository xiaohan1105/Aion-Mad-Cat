using QuestConverter.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("quest_simpleuseitems")]
    public class UseItemQuests
    {
        [XmlElement("id")]
        public List<SimpleUseItem> SimpleUseItems;
    }
}
