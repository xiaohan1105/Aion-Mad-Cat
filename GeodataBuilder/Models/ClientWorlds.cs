using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GeodataBuilder.Models
{
    [XmlRoot("world_id")]
    public class ClientWorlds
    {
        [XmlElement("data")]
        public List<Data> WorldDatas { get; set; }
    }
    public class Data
    {
        [XmlAttribute("id")]
        public int Id { get; set; }
        [XmlText]
        public string WorldName { get; set; }
    }
}
