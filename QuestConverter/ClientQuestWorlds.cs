using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("quest_worlds")]
    public class ClientQuestWorlds
    {
        [XmlElement("quest_world")]
        public List<QuestWorldTemplate> Templates;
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
