using Common.Models;
using GameWorldServer.Model.Animations.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("custom_animations")]
    public class CustomAnimationTemplates : ITemplateFile<CustomAnimationTemplate>
    {
        [XmlElement("custom_animation")]
        public List<CustomAnimationTemplate> Templates { get; set; }

        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class CustomAnimations : DataSet<CustomAnimationTemplate>
    {
        Dictionary<string, List<CustomAnimationTemplate>> m_customAnimationByCategory = new Dictionary<string, List<CustomAnimationTemplate>>();
        protected override void InitData(ITemplateFile<CustomAnimationTemplate> templateFile)
        {
            base.InitData(templateFile);
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                if (!m_customAnimationByCategory.ContainsKey(template.AnimName))
                    m_customAnimationByCategory.Add(template.AnimName, new List<CustomAnimationTemplate>());
                m_customAnimationByCategory[template.AnimName].Add(template);
            }
        }
        public IEnumerable<CustomAnimationTemplate> GetCustomAnimations(string animName) => m_customAnimationByCategory.ContainsKey(animName) ? m_customAnimationByCategory[animName] : null;
    }
}
