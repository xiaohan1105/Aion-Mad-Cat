using Common.Models;
using GameWorldServer.Model.Quests.Templates;
using GameWorldServer.Model.Quests.Templates.Patterns.CollectItems;
using GameWorldServer.Model.Quests.Templates.Patterns.Combines;
using GameWorldServer.Model.Quests.Templates.Patterns.Hunt;
using GameWorldServer.Model.Quests.Templates.Patterns.Talk;
using QuestCore.Templates;
using QuestCore.Templates.Patterns.UseItem;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("quest_ai_patterns")]
    public class QuestAiPatterns : ITemplateFile<QuestAiPattern>
    {
        [XmlElement("quest_ai_pattern", typeof(GameQuestAiPattern))]
        [XmlElement("quest_ai_h_pattern", typeof(GameHuntPattern))]
        [XmlElement("quest_ai_ci_pattern", typeof(GameCollectItemsPattern))]
        [XmlElement("quest_ai_co_pattern", typeof(GameCombinePattern))]
        [XmlElement("quest_ai_t_pattern", typeof(GameTalkPattern))]
        [XmlElement("quest_ai_ui_pattern", typeof(UseItemPattern))]
        public List<QuestAiPattern> Patterns;

        public int Size => Patterns.Count;

        public List<QuestAiPattern> Templates => Patterns;

        public void PostDeserialize(string fileName)
        {
            foreach (var pattern in Patterns)
            {
                pattern.PostDeserialize();
            }
        }
    }
}
