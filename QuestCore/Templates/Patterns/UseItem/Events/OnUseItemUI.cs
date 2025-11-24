using Common.Utilities;
using QuestCore.Templates.Events;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.UseItem.Events
{
    public class OnUseItemUI : OnUseItem
    {
        [XmlElement("use_item")]
        public virtual string UseItem { get; set; }
    }
}
