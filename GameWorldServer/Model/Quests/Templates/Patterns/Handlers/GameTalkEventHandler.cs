using GameWorldServer.Model.Quests.Templates.Events;
using GameWorldServer.Model.Quests.Templates.Patterns.Talk.Events;
using QuestCore.Templates.Events;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Handlers
{
    public class GameTalkEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_t", typeof(OnHyperlinkClickedTalk))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        public override AOnEvent OnLevelUpEvent { get; set; }
        public override AOnEvent OnKilledNpcEvent { get; set; }
        public override AOnEvent OnUseItemEvent { get; set; }
    }
}
