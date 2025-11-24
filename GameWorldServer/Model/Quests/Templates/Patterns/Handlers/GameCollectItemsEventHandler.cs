using GameWorldServer.Model.Quests.Templates.Events;
using GameWorldServer.Model.Quests.Templates.Patterns.CollectItems.Events;
using QuestCore.Templates.Events;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Handlers
{
    public class GameCollectItemsEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_ci", typeof(OnHyperlinkClickedCollectItem))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        public override AOnEvent OnLevelUpEvent { get; set; }
        public override AOnEvent OnKilledNpcEvent { get; set; }
        public override AOnEvent OnUseItemEvent { get; set; }
    }
}
