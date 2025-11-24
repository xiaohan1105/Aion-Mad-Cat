using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates
{
    public class FamiliarContract : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("contract_list")]
        [XmlArrayItem("data")]
        public Contract[] Contracts;

        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            foreach (var contract in Contracts)
            {
                contract.PostDeserialize();
            }
        }
    }
    public class Contract
    {
        [XmlElement("familiar_group_name")]
        public string FamiliarGroupName;
        [XmlElement("familiar_ratio")]
        public int FamiliarRatio;
        [XmlElement("sgrade_ratio")]//Link to familiar_sgrade_ratio.xml
        public string StarGradeRatio;
        [XmlIgnore]
        public FamiliarStarGradeRatio Ratio;
        public void PostDeserialize()
        {
            FamiliarGroupName = Utility.Normalize(FamiliarGroupName);
            StarGradeRatio = Utility.Normalize(StarGradeRatio);
            Ratio = DataManager.Instance.FamiliarStarGradeRatios[StarGradeRatio];
        }
    }
}
