using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.Skills.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("skill_base_clients")]
    public class ClientSkills : ITemplateFile<SkillTemplate>
    {
        [XmlElement("skill_base_client")]
        public List<SkillTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (SkillTemplate template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class SkillTemplateSet : DataSet<SkillTemplate>
    {
        Dictionary<string, SortedSet<SkillTemplate>> m_skillTeamplateByGroupName = new Dictionary<string, SortedSet<SkillTemplate>>();
        protected override void InitData(ITemplateFile<SkillTemplate> templateFile)
        {
            base.InitData(templateFile);
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                if (template.GroupName != null && !m_skillTeamplateByGroupName.ContainsKey(template.GroupName))
                {
                    if (!m_skillTeamplateByGroupName.ContainsKey(template.GroupName))
                        m_skillTeamplateByGroupName.Add(template.GroupName, new SortedSet<SkillTemplate>(new FuncComparer<SkillTemplate>((a, b) => a.Id.CompareTo(b.Id))));
                    m_skillTeamplateByGroupName[template.GroupName].Add(template);
                }
            }
        }
        public IEnumerable<SkillTemplate> GetGroupSkills(string skillGroupName)
        {
            if (m_skillTeamplateByGroupName.ContainsKey(skillGroupName))
            {
                return m_skillTeamplateByGroupName[skillGroupName];
            }
            return null;
        }
    }
}
