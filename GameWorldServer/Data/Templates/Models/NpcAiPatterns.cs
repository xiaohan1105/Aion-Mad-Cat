using Common.Models;
using GameWorldServer.Model.Ai.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("npc_ai_patterns")]
    public class NpcAiPatterns : ITemplateFile<GameNpcAiPattern>
    {
        [XmlElement("npc_ai_pattern")]
        public List<GameNpcAiPattern> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var pattern in Templates)
            {
                pattern.PostDeserialize();
            }
        }
    }
}
