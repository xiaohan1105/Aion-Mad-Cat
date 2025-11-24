using Common.Models;
using GameWorldServer.Model.Skills.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_pc_skill_skins")]
    public class SkillSkinTemplates : ITemplateFile<SkillSkinTemplate>
    {
        [XmlElement("client_pc_skill_skin")]
        public List<SkillSkinTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class SkillSkinTemplateSet : DataSet<SkillSkinTemplate>
    {
        Dictionary<string, SkillSkinTemplate> m_skinSkillTeamplateByGroupName = new Dictionary<string, SkillSkinTemplate>();
        protected override void InitData(ITemplateFile<SkillSkinTemplate> templateFile)
        {
            base.InitData(templateFile);
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                if (template.SkillGroupName != null && !m_skinSkillTeamplateByGroupName.ContainsKey(template.SkillGroupName))
                {
                    if (!m_skinSkillTeamplateByGroupName.ContainsKey(template.SkillGroupName))
                        m_skinSkillTeamplateByGroupName.Add(template.SkillGroupName, template);
                }
            }
        }
        public SkillSkinTemplate GetSkinTemplate(string skillGroupName)
        {
            if (m_skinSkillTeamplateByGroupName.ContainsKey(skillGroupName))
            {
                return m_skinSkillTeamplateByGroupName[skillGroupName];
            }
            return null;
        }
    }
}
