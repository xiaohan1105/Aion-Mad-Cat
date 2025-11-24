using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("quest_world")]
    public class QuestWorldTemplate
    {
        [XmlElement("id")]
        public short Id;
        [XmlElement("name")]
        public string Name;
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
            Name = Program.Normalize(Name);
            WorldSetting = Program.Normalize(WorldSetting);
            World1 = Program.Normalize(World1);
            World2 = Program.Normalize(World2);
            World3 = Program.Normalize(World3);
            World4 = Program.Normalize(World4);
        }
    }
}