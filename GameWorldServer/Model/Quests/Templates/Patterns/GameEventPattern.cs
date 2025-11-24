using GameWorldServer.Model.Quests.Templates.Actions;
using GameWorldServer.Model.Quests.Templates.Conditions;
using QuestCore.Templates.Actions;
using QuestCore.Templates.Conditions;
using QuestCore.Templates.Patterns;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns
{
    public class GameEventPattern : EventPattern
    {
        [XmlArray("conditions")]
        #region Conditions
        [XmlArrayItem("is_hyperlink", typeof(GameIsHyperlink))]
        [XmlArrayItem("is_quest_state", typeof(GameIsQuestState))]
        [XmlArrayItem("is_target", typeof(GameIsTarget))]
        [XmlArrayItem("collected_items", typeof(GameCollectedItems))]
        #endregion
        public override List<ACondition> Conditions { get; set; }

        [XmlArray("actions")]
        #region Actions
        [XmlArrayItem("show_html_page", typeof(GameShowHtmlPage))]
        [XmlArrayItem("close_dialog", typeof(GameCloseDialog))]
        [XmlArrayItem("start_quest", typeof(GameStartQuest))]
        [XmlArrayItem("set_section", typeof(GameSetSection))]
        [XmlArrayItem("set_quest_state", typeof(GameSetQuestState))]
        [XmlArrayItem("complete_quest", typeof(GameCompleteQuest))]
        #endregion
        public override List<AAction> Actions { get; set; }
    }
}
