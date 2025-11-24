using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    [XmlRoot("quest_world")]
    public class QuestWorldTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("world_setting")]
        public string WorldSetting;
        [XmlElement("world1")]
        public string World1;
        [XmlElement("world2")]
        public string World2;
        [XmlElement("world3")]
        public string World3;
        [XmlElement("world4")]
        public string World4;

        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            World1 = Utility.Normalize(World1);
            World2 = Utility.Normalize(World2);
            World3 = Utility.Normalize(World3);
            World4 = Utility.Normalize(World4);
        }
    }
}
