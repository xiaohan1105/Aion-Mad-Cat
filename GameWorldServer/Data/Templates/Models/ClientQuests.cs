using Common.Models;
using GameWorldServer.Model.Quests.Templates;
using QuestCore.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("quests")]
    public class ClientQuests : ITemplateFile<GameQuestTemplate>
    {
        [XmlElement("quest")]
        public List<GameQuestTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
