using Common.Models;
using Common.Utilities;
using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates
{
    public class QuestRandomRewardTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("items")]
        [XmlArrayItem("data")]
        public QuestRandomRewardItem[] QuestRandomRewardItems;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (QuestRandomRewardItems != null)
            {
                foreach (var item in QuestRandomRewardItems)
                {
                    item.PostDeserialize();
                }
                Array.Sort(QuestRandomRewardItems, (a, b) => a.Prob.CompareTo(b.Prob));
            }
        }
    }
    public class QuestRandomRewardItem
    {
        [XmlElement("item")]
        public string ItemName;
        [XmlElement("item_count")]
        public long ItemCount;
        [XmlElement("prob")]
        public int Prob;
        public void PostDeserialize()
        {
            ItemName = Utility.Normalize(ItemName);
        }
    }
}
