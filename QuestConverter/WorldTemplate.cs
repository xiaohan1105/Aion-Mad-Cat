using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    public class WorldTemplate
    {
        [XmlAttribute("id")]
        public uint Id;
        [XmlAttribute("name")]
        public string Name;

        public void PostDeserialize()
        {
            Name = Program.Normalize(Name);
        }
    }
}
