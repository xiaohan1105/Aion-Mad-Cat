using QuestConverter.Patterns;
using QuestConverter.Patterns.CollectItems;
using QuestConverter.Patterns.Combine;
using QuestConverter.Patterns.Hunt;
using QuestConverter.Patterns.Talk;
using QuestConverter.Patterns.UseItem;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestConverter
{
    [XmlType(AnonymousType = true)]
    [XmlRoot("quest_ai_patterns", Namespace = "", IsNullable = false)]
    public class QuestAiPatterns
    {
        [XmlElement("quest_ai_h_pattern", Type = typeof(HuntPattern))]
        [XmlElement("quest_ai_ci_pattern", Type = typeof(CollectItemsPattern))]
        [XmlElement("quest_ai_co_pattern", Type = typeof(CombinePattern))]
        [XmlElement("quest_ai_t_pattern", Type = typeof(TalkPattern))]
        [XmlElement("quest_ai_ui_pattern", Type = typeof(UseItemPattern))]
        public List<QuestAiPattern> Patterns;
    }
}
