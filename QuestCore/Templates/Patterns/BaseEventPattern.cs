using QuestCore.Templates.Actions;
using QuestCore.Templates.Conditions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns
{
    public class BaseEventPattern : EventPattern
    {
        [XmlArray("conditions")]
        #region Conditions
        [XmlArrayItem("is_hyperlink", typeof(IsHyperlink))]
        [XmlArrayItem("is_quest_state", typeof(IsQuestState))]
        [XmlArrayItem("is_target", typeof(IsTarget))]
        [XmlArrayItem("collected_items", typeof(CollectedItems))]
        #endregion
        public override List<ACondition> Conditions { get; set; }

        [XmlArray("actions")]
        #region Actions
        [XmlArrayItem("show_html_page", typeof(ShowHtmlPage))]
        [XmlArrayItem("close_dialog", typeof(CloseDialog))]
        [XmlArrayItem("start_quest", typeof(StartQuest))]
        [XmlArrayItem("set_section", typeof(SetSection))]
        [XmlArrayItem("set_quest_state", typeof(SetQuestState))]
        [XmlArrayItem("complete_quest", typeof(CompleteQuest))]
        #endregion
        public override List<AAction> Actions { get; set; }
    }
}
