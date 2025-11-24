using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("npcs")]
    public class NpcTemplates : ITemplateFile<NpcTemplate>
    {
        [XmlElement("npc")]
        public List<NpcTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (NpcTemplate template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
