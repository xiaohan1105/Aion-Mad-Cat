using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates.Enchantment;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("exceed_skillsets")]
    public class ExceedSkillSets : ITemplateFile<ExceedSkillSet>
    {
        [XmlElement("exceed_skillset")]
        public List<ExceedSkillSet> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (ExceedSkillSet template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
