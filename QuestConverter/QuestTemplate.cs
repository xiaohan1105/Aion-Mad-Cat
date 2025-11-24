using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    public class QuestTemplate
    {
        [XmlElement("id")]
        public int Id;
        [XmlElement("name")]
        public string Name;
        /// <summary>
        /// Quest World
        /// </summary>
        [XmlElement("category2")]
        public string Category2;

        public void PostDeserialize()
        {
            Name = Program.Normalize(Name);
            Category2 = Program.Normalize(Category2);
        }
    }
}
