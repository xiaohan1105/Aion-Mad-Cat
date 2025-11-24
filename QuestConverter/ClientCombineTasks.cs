using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlRoot("quest_combinetasks")]
    public class ClientCombineTasks
    {
        [XmlElement("id")]
        public List<ClientCombineTask> CombinationQuests;
    }
}
