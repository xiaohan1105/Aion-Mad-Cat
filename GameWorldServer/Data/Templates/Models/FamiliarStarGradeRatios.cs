using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("familiar_sgrade_ratios")]
    public class FamiliarStarGradeRatios : ITemplateFile<FamiliarStarGradeRatio>
    {
        [XmlElement("familiar_sgrade_ratio")]
        public List<FamiliarStarGradeRatio> Templates { get; set; }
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
