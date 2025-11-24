using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("robots")]
    public class Robots : ITemplateFile<RobotTemplate>
    {
        [XmlElement("robot")]
        public List<RobotTemplate> Templates { get; set; }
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
