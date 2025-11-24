using QuestConverter.Models;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("quest_simplecollectitems")]
    public class CollectItemQuests
    {
        [XmlElement("id")]
        public List<SimpleCollectItem> SimpleCollectItems;
    }
}
