using Common.Models;
using Common.Utilities;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("strings")]
    public class ClientStrings : ITemplateFile<ClientStringTemplate>
    {
        [XmlElement("string")]
        public List<ClientStringTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (ClientStringTemplate template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    [XmlRoot("strings")]
    public class ClientStringTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlIgnore]
        public int AionId => Id * 2 + 1;
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("body")]
        public string Body;
        [XmlElement("message_type")]
        public string MessageType;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
        }

    }
}
