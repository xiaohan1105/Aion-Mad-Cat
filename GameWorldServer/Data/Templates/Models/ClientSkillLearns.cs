using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.Skills.Templates;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_skill_learns")]
    public class ClientSkillLearns : ITemplateFile<SkillLearnTemplate>
    {
        [XmlElement("client_skill_learn")]
        public List<SkillLearnTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (SkillLearnTemplate template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class SkillLearnTemplateSet : DataSet<SkillLearnTemplate>
    {
        Dictionary<string, SortedSet<SkillLearnTemplate>> m_skillTeamplateByGroupName = new Dictionary<string, SortedSet<SkillLearnTemplate>>();
        Match GetMatch(string skillName) => Regex.Match(skillName, @"^(\w{1,2})_(equip)?_?(dark|light)?_?(.*)_G(\d+)$", RegexOptions.IgnoreCase);//EL_Dark_Slave_StormServent_G2
        protected override void InitData(ITemplateFile<SkillLearnTemplate> templateFile)
        {
            base.InitData(templateFile);
            var templates = templateFile.Templates;
            Match match; string name;
            foreach (var template in templates)
            {
                match = GetMatch(template.SkillName);
                if (match.Success)
                {
                    name = match.Groups[1].Value == "p" ? $"{match.Groups[1]}_{match.Groups[2]}_{match.Groups[4]}" : $"{match.Groups[1]}_{match.Groups[4]}";//1 => Short class name or P = Passive skill 2 => Equip, 3 => Race if not null, 4 => skill group name, 5 => lvl
                    template.StackLevel = byte.Parse(match.Groups[5].Value);
                    if (!m_skillTeamplateByGroupName.ContainsKey(name))
                    {
                        m_skillTeamplateByGroupName.Add(name, new SortedSet<SkillLearnTemplate>(new FuncComparer<SkillLearnTemplate>((a, b) => a.StackLevel.CompareTo(b.StackLevel))));
                    }
                    m_skillTeamplateByGroupName[name].Add(template);
                }
            }
        }
        public IEnumerable<SkillLearnTemplate> GetSkills(string skillName)
        {
            var match = GetMatch(skillName);
            if (match.Success)
            {
                skillName = match.Groups[1].Value;
            }
            if (m_skillTeamplateByGroupName.ContainsKey(skillName))
            {
                return m_skillTeamplateByGroupName[skillName];
            }
            return null;
        }
    }
}
