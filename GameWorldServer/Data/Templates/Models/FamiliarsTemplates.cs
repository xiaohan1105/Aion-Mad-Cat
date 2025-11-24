using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("familiars")]
    public  class FamiliarsTemplates : ITemplateFile<FamiliarTemplate>
    {
        [XmlElement("familiar")]
        public List<FamiliarTemplate> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class FamiliarTemplateSet : DataSet<FamiliarTemplate>
    {
        Dictionary<string, List<FamiliarTemplate>> m_familiarTeamplateByGroupName = new Dictionary<string, List<FamiliarTemplate>>();
        protected override void InitData(ITemplateFile<FamiliarTemplate> templateFile)
        {
            base.InitData(templateFile);
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                if (template.FamiliarGroupSet != null)
                {
                    if (!m_familiarTeamplateByGroupName.ContainsKey(template.FamiliarGroupSet))
                        m_familiarTeamplateByGroupName.Add(template.FamiliarGroupSet, new List<FamiliarTemplate>());

                    m_familiarTeamplateByGroupName[template.FamiliarGroupSet].Add(template);
                }
            }
        }
        public ICollection<FamiliarTemplate> GetGroup(string groupSetName) => m_familiarTeamplateByGroupName.ContainsKey(groupSetName) ? m_familiarTeamplateByGroupName[groupSetName] : new List<FamiliarTemplate>();
    }
}
