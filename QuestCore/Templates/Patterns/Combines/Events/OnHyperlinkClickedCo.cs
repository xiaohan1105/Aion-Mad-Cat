using Common.Utilities;
using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.Talk.Events;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Combines.Events
{
    public class OnHyperlinkClickedCo : OnHyperlinkClicked
    {
        [XmlElement("acquired_npc")]
        public virtual string AcquiredNpc { get; set; }
        [XmlElement("reward_npc")]
        public virtual string RewardNpc { get; set; }
        [XmlElement("combineskill")]
        public virtual string Combineskill { get; set; }
        [XmlElement("combine_skillpoint")]
        public virtual short CombineSkillpoint { get; set; }
        [XmlElement("recipe_name")]
        public virtual string RecipeName { get; set; }
        [XmlElement("give_item")]
        public virtual ItemTag[] GiveItems { get; set; }
        [XmlElement("product_item")]
        public virtual ItemTag ProductItem { get; set; }
        public override void PostDeserialize(IQuestAiPattern questAiPattern)
        {
            base.PostDeserialize(questAiPattern);
            AcquiredNpc = Utility.Normalize(AcquiredNpc);
            Combineskill = Utility.Normalize(Combineskill);
            RecipeName = Utility.Normalize(RecipeName);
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
            ProductItem?.PostDeserialize();
            RewardNpc = Utility.Normalize(RewardNpc);
            if (RewardNpc == null)
            {
                RewardNpc = AcquiredNpc;
            }
        }
    }
}
