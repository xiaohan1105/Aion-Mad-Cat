using GameWorldServer.Model.Quests.Templates.Events;
using GameWorldServer.Model.Quests.Templates.Patterns.Combines.Events;
using GameWorldServer.Model.Quests.Templates.Patterns.Hunt.Events;
using QuestCore.Templates.Events;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Handlers
{
    public class GameCombineEventHandler : EventHandlers
    {
        [XmlElement("on_hyperlink_clicked_co", typeof(OnHyperlinkClickedCombine))]
        public override AOnEvent OnHyperlinkClickedEvent { get; set; }
        public override AOnEvent OnLevelUpEvent { get; set; }
        public override AOnEvent OnKilledNpcEvent { get; set; }
        public override AOnEvent OnUseItemEvent { get; set; }
    }
}
