using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    public class ItemList
    {
        [XmlAttribute("class")]
        public PlayerClass PlayerCharacterClass;
        [XmlElement("item")]
        public ItemIdCountPair[] Items;
    }
    public class ItemIdCountPair
    {
        [XmlAttribute("id")]
        public int Id;
        [XmlAttribute("count")]
        public int Count;
    }
}
