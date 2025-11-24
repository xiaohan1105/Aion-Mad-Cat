using GameWorldServer.Model.Quests.Templates.Events;
using GameWorldServer.Model.Quests.Templates.Patterns.Hunt.Events;
using QuestCore.Templates.Events;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Handlers
{
    public class GameHuntEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_h", typeof(OnHyperlinkClickedHunt))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        [XmlElement("on_killed_npc_h", typeof(OnKilledNpcHunt))]
        public override AOnEvent OnKilledNpcEvent { get; set; }
        public override AOnEvent OnLevelUpEvent { get; set; }
        public override AOnEvent OnUseItemEvent { get; set; }
    }
}
