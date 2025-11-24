using Common.Models;
using GameWorldServer.Model.World.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("airlines")]
    public class Airlines : ITemplateFile<Airline>
    {
        [XmlElement("airline")]
        public List<Airline> Templates { get; set; }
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
