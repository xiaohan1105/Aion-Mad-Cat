using Common.Models;
using GameWorldServer.Model.Skills.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("skill_charge_clients")]
    public class ClientSkillCharges : ITemplateFile<SkillChargeTemplate>
    {
        [XmlElement("skill_charge_client")]
        public List<SkillChargeTemplate> Templates { get; set; }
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
