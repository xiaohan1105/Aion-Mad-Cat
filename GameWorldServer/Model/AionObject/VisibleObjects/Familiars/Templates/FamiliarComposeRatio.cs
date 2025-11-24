using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates
{
    public class FamiliarComposeRatio : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("compose_tier_grade")]
        public FamiliarTierGrade ComposeTierGrade;
        [XmlElement("compose_star_grade")]
        public byte ComposeStarGrade;
        [XmlArray("compose_info_list")]
        [XmlArrayItem("data")]
        public ComposeInfo[] ComposeInfos;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            foreach (var info in ComposeInfos)
            {
                info.PostDeserialize();
            }
        }
    }
    public class ComposeInfo
    {
        [XmlElement("compose_info_count")]
        public byte ComposeInfoCount;
        [XmlElement("compose_ratio")]
        public int ComposeRatio;
        [XmlElement("compose_price")]
        public long ComposePrice;
        [XmlElement("compose_success")]
        public string ComposeSuccess;
        [XmlElement("compose_fail")]
        public string ComposeFail;
        [XmlIgnore]
        public FamiliarContract SuccessContract;
        [XmlIgnore]
        public FamiliarContract FailContract;
        public void PostDeserialize()
        {
            ComposeSuccess = Utility.Normalize(ComposeSuccess);
            ComposeFail = Utility.Normalize(ComposeFail);

            SuccessContract = DataManager.Instance.FamiliarContracts[ComposeSuccess];
            FailContract = DataManager.Instance.FamiliarContracts[ComposeFail];
        }
    }
}
