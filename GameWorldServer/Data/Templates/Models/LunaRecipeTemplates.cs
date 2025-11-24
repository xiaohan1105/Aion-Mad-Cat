using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Luna.Enums;
using GameWorldServer.Model.Luna.Templates;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_luna_recipes")]
    public class LunaRecipeTemplates : ITemplateFile<LunaRecipeTemplate>
    {
        [XmlElement("client_luna_recipe")]
        public List<LunaRecipeTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class LunaRecipeTemplateSet : DataSet<LunaRecipeTemplate>
    {
        Dictionary<LuneRecipeGroup, List<LunaRecipeTemplate>> m_lunaRecipesByGroup = new Dictionary<LuneRecipeGroup, List<LunaRecipeTemplate>>();
        protected override void InitData(ITemplateFile<LunaRecipeTemplate> templateFile)
        {
            base.InitData(templateFile);
            foreach (var template in templateFile.Templates)
            {
                if (!m_lunaRecipesByGroup.ContainsKey(template.SetGroup))
                    m_lunaRecipesByGroup.Add(template.SetGroup, new List<LunaRecipeTemplate>());

                m_lunaRecipesByGroup[template.SetGroup].Add(template);
            }
        }
        public IEnumerable<LunaRecipeTemplate> GetGroup(LuneRecipeGroup group, Race race)
        {
            if (m_lunaRecipesByGroup.ContainsKey(group))
            {
                return m_lunaRecipesByGroup[group].Where(r => r.QualificationRace == race || r.QualificationRace == Race.All);
            }
            return null;
        }
    }
}
