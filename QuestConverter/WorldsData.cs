using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("worlds")]
    public class WorldsData
    {
        [XmlElement("world")]
        public List<WorldTemplate> Templates;

        public int GetSize() => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
