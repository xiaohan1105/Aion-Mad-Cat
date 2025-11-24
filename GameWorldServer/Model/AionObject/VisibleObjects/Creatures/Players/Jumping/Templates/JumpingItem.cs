using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates
{
    public class JumpingItem : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("item_expansion")]
        [XmlArrayItem("data")]
        public ItemExpansion[] ItemExpansions;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (ItemExpansions != null)
            {
                foreach (var item in ItemExpansions)
                {
                    item.PostDeserialize();
                }
            }
        }
        public class ItemExpansion
        {
            [XmlElement("item_name")]
            public string ItemName;
            [XmlElement("item_count")]
            public long ItemCount;
            public void PostDeserialize()
            {
                ItemName = Utility.Normalize(ItemName);
            }
        }
    }
}
