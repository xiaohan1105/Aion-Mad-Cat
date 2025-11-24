using Common.Models;
using GameWorldServer.Model.World.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_zonemap_hotspots")]
    public class ClientHotspots : ITemplateFile<Hotspot>
    {
        [XmlElement("client_zonemap_hotspot")]
        public List<Hotspot> Templates { get; set; }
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
