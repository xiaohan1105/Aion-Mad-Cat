using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Skills.Templates
{
    public class VisionStigmaTreeTemplate : ITemplate
    {
        public int Id => 0;
        public string Name => string.Empty;
        [XmlAttribute("class")]
        public PlayerClass PlayerClass;
        [XmlElement("vision_stigma")]
        public List<VisionStigma> VisionStigmas;
        [XmlElement("default_skill")]
        public string DefaultSkill;
        public void PostDeserialize()
        {
            foreach (var hidden in VisionStigmas)
            {
                hidden.PostDeserialize();
            }
            DefaultSkill = Utility.Normalize(DefaultSkill);
        }
    }
    public class VisionStigma
    {
        [XmlArray("custom_stigmas")]
        [XmlArrayItem("stigma")]
        public string[] CostumStigmas;
        [XmlElement("required")]
        public string Required;
        [XmlElement("vision_skill")]
        public string VisionSkill;
        public void PostDeserialize()
        {
            if (CostumStigmas != null)
                Array.ForEach(CostumStigmas, s => s = Utility.Normalize(s));
            Required = Utility.Normalize(Required);
            VisionSkill = Utility.Normalize(VisionSkill);
        }
    }
}
