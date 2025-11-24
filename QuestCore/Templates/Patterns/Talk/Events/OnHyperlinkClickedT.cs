using Common.Utilities;
using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Talk.Events
{
    public class OnHyperlinkClickedT : OnHyperlinkClicked
    {
        [XmlElement("acquired_npc")]
        public virtual string AcquiredNpc { get; set; }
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
            AcquiredNpc = Utility.Normalize(AcquiredNpc);
            RewardNpc = Utility.Normalize(RewardNpc);
            if (RewardNpc == null)
            {
                RewardNpc = AcquiredNpc;
            }
        }
    }
    public class TalkNpcTag
    {
        [XmlAttribute("section_val")]
        public virtual short SectionVal { get; set; } = 1;
        [XmlText]
        public virtual string Name { get; set; }
        public void PostDeserialize()
        {
            SectionVal--;
            Name = Utility.Normalize(Name);
        }
    }
    public class ItemTag
    {
        [XmlAttribute("section_val")]
        public virtual short SectionVal { get; set; } = 1;
        [XmlText]
        public virtual string m_item { get; set; }

        [XmlIgnore]
        public QuestItem Item;
        public void PostDeserialize()
        {
            if (SectionVal > 0)
                SectionVal--;
            string[] questItemStr = m_item.Split(' ');
            Item = new QuestItem(Utility.Normalize(questItemStr[0]), questItemStr.Length > 1 ? long.Parse(questItemStr[1]) : 1);
        }
    }
}
