using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Common
{
    [XmlRoot("strings")]
    public class ClientStringTemplate : IPostDeserializeAwareTemplate
    {
        [XmlElement("id")]
        public int Id;
        [XmlElement("name")]
        public string Name;
        [XmlElement("body")]
        public string Body;

        protected override string[] GetRejectedElements()
        {
            return null;
        }

        protected override List<XmlElement> GetOtherElements()
        {
            return null;
        }

        public override void PostDeserialize()
        {
            base.PostDeserialize();
            Name = Normalize(Name);
        }

    }
}
