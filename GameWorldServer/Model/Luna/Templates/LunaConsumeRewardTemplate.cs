using Common.Models;
using Common.Utilities;
using System.Collections.Generic;
using System.Xml.Serialization;


namespace GameWorldServer.Model.Luna.Templates
{
    public class LunaConsumeRewardTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("luna_sum_count")]
        public int LunaSumCount;
        [XmlElement("gacha_cost")]
        public int GachaCost;
        [XmlElement("create_1")]
        public string Create_1;
        [XmlElement("num_1")]
        public int Num_1;
        [XmlElement("create_2")]
        public string Create_2;
        [XmlElement("num_2")]
        public int Num_2;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Create_1 = Utility.Normalize(Create_1);
            Create_2 = Utility.Normalize(Create_2);
        }
    }
}
