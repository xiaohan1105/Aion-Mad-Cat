using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class MultiReturnTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("return_loc_list")]
        [XmlArrayItem("data")]
        public ReturnLocation[] ReturnLocations;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            foreach (var loc in ReturnLocations)
            {
                loc.PostDeserialize();
            }
        }
    }
    public class ReturnLocation
    {
        [XmlElement("return_alias")]
        public string ReturnAlias;
        [XmlElement("return_worldid")]
        public int ReturnWorldid;
        [XmlElement("return_desc")]
        public string ReturnDesc;
        public void PostDeserialize()
        {
            ReturnAlias = Utility.Normalize(ReturnAlias);
            ReturnDesc = Utility.Normalize(ReturnDesc);
        }
    }
}
