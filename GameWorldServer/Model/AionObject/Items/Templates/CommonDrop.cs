using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class CommonDrop : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("items")]
        [XmlArrayItem("data")]
        public CommonItem[] Items;

        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if(Items != null)
            {
                foreach (var item in Items)
                {
                    item.PostDeserialize();
                }
            }
        }

        public class CommonItem
        {
            [XmlElement("item")]
            public string ItemName;
            [XmlElement("item_count")]
            public uint Count = 1;
            [XmlElement("prob")]
            public int Prob = -1;
            public void PostDeserialize()
            {
                ItemName = Utility.Normalize(ItemName);
            }
        }
    }
}
