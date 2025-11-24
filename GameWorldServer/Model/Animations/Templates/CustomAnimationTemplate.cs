using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.Animations.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Animations.Templates
{
    public class CustomAnimationTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc;
        [XmlIgnore]
        public ClientStringTemplate Description;
        [XmlElement("type")]
        public AnimType Type;
        [XmlElement("custom_anim_name")]
        public string AnimName;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
            if (Desc != null && DataManager.Instance.Strings.Contains(Desc))
            {
                Description = DataManager.Instance.Strings[Desc];
            }
            AnimName = Utility.Normalize(AnimName);
        }

    }
}
