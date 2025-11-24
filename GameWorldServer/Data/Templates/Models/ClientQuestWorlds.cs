using Common.Models;
using GameWorldServer.Model.World.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("quest_worlds")]
    public class ClientQuestWorlds : ITemplateFile<QuestWorldTemplate>
    {
        [XmlElement("quest_world")]
        public List<QuestWorldTemplate> Templates { get; set; }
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
