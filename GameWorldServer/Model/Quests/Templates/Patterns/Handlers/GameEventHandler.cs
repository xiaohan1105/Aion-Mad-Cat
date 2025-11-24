using GameWorldServer.Model.Quests.Templates.Events;
using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Handlers
{
    public class GameEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked", typeof(OnGameBaseEvent))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        [XmlElement("on_level_up", typeof(OnGameBaseEvent))]
        public override AOnEvent OnLevelUpEvent { get; set; }
        [XmlElement("on_killed_npc", typeof(OnGameBaseEvent))]
        public override AOnEvent OnKilledNpcEvent { get; set; }
        [XmlElement("on_use_item", typeof(OnGameBaseEvent))]
        public override AOnEvent OnUseItemEvent { get; set; }
    }
}
