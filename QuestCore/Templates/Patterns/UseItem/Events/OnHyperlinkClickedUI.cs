using Common.Utilities;
using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.Talk.Events;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.UseItem.Events
{
    public class OnHyperlinkClickedUI : OnHyperlinkClicked
    {
        [XmlElement("use_item")]
        public virtual string UseItem { get; set; }
        [XmlElement("reward_npc")]
        public virtual string RewardNpc { get; set; }
        [XmlElement("give_item")]
        public virtual ItemTag[] GiveItems { get; set; }
        [XmlElement("remove_item")]
        public virtual ItemTag[] RemoveItems { get; set; }
        [XmlElement("talk_npc")]
        public virtual TalkNpcTag[] TalkNpcs { get; set; }
        [XmlElement("con_quest")]
        public virtual int? ConQuestId { get; set; }//Continue quest
        [XmlElement("item_check")]
        public virtual bool ItemCheck { get; set; } = false;
        [XmlElement("party_drop")]
        public virtual bool PartyDrop { get; set; } = false;
        public override void PostDeserialize(IQuestAiPattern questAiPattern)
        {
            base.PostDeserialize(questAiPattern);
            UseItem = Utility.Normalize(UseItem);
            RewardNpc = Utility.Normalize(RewardNpc);
            if (TalkNpcs != null)
            {
                foreach (var npc in TalkNpcs)
                {
                    npc.PostDeserialize();
                }
                var tmpNpc = new TalkNpcTag[TalkNpcs.Length];
                for (int i = 0; i < TalkNpcs.Length; i++)
                {
                    if (TalkNpcs[i].SectionVal < TalkNpcs.Length)
                        tmpNpc[TalkNpcs[i].SectionVal] = TalkNpcs[i];
                }
                TalkNpcs = tmpNpc;
            }
            if (GiveItems != null)
            {
                foreach (var item in GiveItems)
                {
                    item.PostDeserialize();
                }
                var tmpItems = new ItemTag[GiveItems.Length];
                for (int i = 0; i < GiveItems.Length; i++)
                {
                    if (GiveItems[i].SectionVal < GiveItems.Length)
                        tmpItems[GiveItems[i].SectionVal] = GiveItems[i];
                }
                GiveItems = tmpItems;
            }
            if (RemoveItems != null)
            {
                foreach (var item in RemoveItems)
                {
                    item.PostDeserialize();
                }
                var tmpItems = new ItemTag[RemoveItems.Length];
                for (int i = 0; i < RemoveItems.Length; i++)
                {
                    if (RemoveItems[i].SectionVal < RemoveItems.Length)
                        tmpItems[RemoveItems[i].SectionVal] = RemoveItems[i];
                }
                RemoveItems = tmpItems;
            }
        }
    }
}
