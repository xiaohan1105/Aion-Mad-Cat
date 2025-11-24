using Common.Utilities;
using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Hunt.Events
{
    public class OnHyperlinkClickedH : OnHyperlinkClicked
    {
        [XmlElement("acquired_npc")]
        public virtual string AcquiredNpc { get; set; }
        [XmlElement("reward_npc")]
        public virtual string RewardNpc { get; set; }
        public override void PostDeserialize(IQuestAiPattern questAiPattern)
        {
            base.PostDeserialize(questAiPattern);
            AcquiredNpc = Utility.Normalize(AcquiredNpc);
            RewardNpc = Utility.Normalize(RewardNpc);
            if (RewardNpc == null)
            {
                RewardNpc = AcquiredNpc;
            }
        }
    }
}
