using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("quests")]
    public class ClientQuests
    {
        [XmlElement("quest")]
        public List<QuestTemplate> Templates;

        public int GetSize() => Templates.Count;

        public void PostDeserialize()
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
