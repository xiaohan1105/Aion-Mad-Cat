using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Skills.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("vision_stigma_trees")]
    public class VisionStigmaTreeTemplates : ITemplateFile<VisionStigmaTreeTemplate>
    {
        [XmlElement("vision_stigma_tree")]
        public List<VisionStigmaTreeTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class VisionStigmaTreesInfo : DataSet<VisionStigmaTreeTemplate>
    {
        protected Dictionary<PlayerClass, VisionStigmaTreeTemplate> m_treesByClass = new Dictionary<PlayerClass, VisionStigmaTreeTemplate>();
        protected override void InitData(ITemplateFile<VisionStigmaTreeTemplate> templateFile)
        {
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                m_treesByClass.Add(template.PlayerClass, template);
            }
        }
        public VisionStigmaTreeTemplate this[PlayerClass playerClass] => m_treesByClass.ContainsKey(playerClass) ? m_treesByClass[playerClass] : null;
    }
}
