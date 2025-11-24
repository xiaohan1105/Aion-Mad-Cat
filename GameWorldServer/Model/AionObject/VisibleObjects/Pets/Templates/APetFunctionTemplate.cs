using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates
{
    public class APetFunctionTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc;
        public virtual void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
        }
    }
}
