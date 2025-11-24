using Common.Models;
using GameWorldServer.Model.World.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("airports")]
    public class Airports : ITemplateFile<Airport>
    {
        [XmlElement("airport")]
        public List<Airport> Templates { get; set; }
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
