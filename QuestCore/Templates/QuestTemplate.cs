using Common.Models;
using Common.Models.Enums;
using QuestCore.Enums;
using System.Xml.Serialization;

namespace QuestCore.Templates
{
    public abstract class QuestTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public virtual string Desc { get; set; }
        [XmlElement("category1")]
        public virtual QuestCategory Category1 { get; set; }
        /// <summary>
        /// Quest World
        /// </summary>
        [XmlElement("category2")]
        public virtual string Category2 { get; set; }
        [XmlElement("extra_category")]
        public virtual QuestExtraCategory ExtraCategory { get; set; }
        [XmlElement("target_type")]
        public virtual QuestTargetType TargetType { get; set; } = QuestTargetType.General;
        [XmlElement("client_level")]
        public virtual short client_level { get; set; }
        [XmlElement("cannot_giveup")]
        public virtual bool cannot_giveup { get; set; } = false;
        [XmlElement("cannot_share")]
        public virtual bool cannot_share { get; set; } = false;
        #region permitteds and conditions
        [XmlElement("max_repeat_count")]
        public virtual short MaxRepeatCount { get; set; } = 1;
        [XmlElement("minlevel_permitted")]
        public virtual short MinlevelPermitted { get; set; }
        [XmlElement("maxlevel_permitted")]
        public virtual short MaxlevelPermitted { get; set; }
        [XmlElement("gender_permitted")]
        public virtual Gender GenderPermitted { get; set; } = Gender.All;
        [XmlElement("title")]
        public virtual string TitleCond { get; set; }
        [XmlElement("areas")]
        public virtual string areas { get; set; }
        [XmlElement("quest_repeat_cycle")]
        public virtual string quest_repeat_cycle { get; set; }
        [XmlElement("quest_permitted_worlds")]
        public virtual string m_worldPermitted { get; set; }
        [XmlElement("npcfaction_name")]
        public virtual string npcfaction_name { get; set; }
        [XmlElement("class_permitted")]
        public virtual string m_class_permitted { get; set; }
        [XmlElement("race_permitted")]
        public virtual string m_race_permitted { get; set; }

        [XmlElement("finished_quest_cond1")]
        public virtual string FinishedQuestCond1 { get; set; }
        [XmlIgnore]
        public virtual byte FinishedQuestCond1Count { get; set; }
        [XmlElement("finished_quest_cond2")]
        public virtual string FinishedQuestCond2 { get; set; }
        [XmlIgnore]
        public virtual byte FinishedQuestCond2Count { get; set; }
        [XmlElement("finished_quest_cond3")]
        public virtual string FinishedQuestCond3 { get; set; }
        [XmlIgnore]
        public virtual byte FinishedQuestCond3Count { get; set; }
        [XmlElement("finished_quest_cond4")]
        public virtual string FinishedQuestCond4 { get; set; }
        [XmlIgnore]
        public virtual byte FinishedQuestCond4Count { get; set; }
        [XmlElement("finished_quest_cond5")]
        public virtual string FinishedQuestCond5 { get; set; }
        [XmlIgnore]
        public virtual byte FinishedQuestCond5Count { get; set; }
        [XmlElement("finished_quest_cond6")]
        public virtual string FinishedQuestCond6 { get; set; }
        [XmlIgnore]
        public virtual byte FinishedQuestCond6Count { get; set; }
        #endregion
        #region Item collects
        [XmlElement("collect_progress")]
        public virtual int? CollectProgress { get; set; }

        [XmlElement("collect_item1")]
        public virtual string m_collect_item1 { get; set; }
        [XmlElement("collect_item2")]
        public virtual string m_collect_item2 { get; set; }
        [XmlElement("collect_item3")]
        public virtual string m_collect_item3 { get; set; }
        [XmlElement("collect_item4")]
        public virtual string m_collect_item4 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CollectItem1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CollectItem2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CollectItem3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CollectItem4 { get; set; }
        #endregion
        #region Work items
        [XmlElement("quest_work_item1")]
        public virtual string m_quest_work_item1 { get; set; }
        [XmlElement("quest_work_item2")]
        public virtual string m_quest_work_item2 { get; set; }
        [XmlElement("quest_work_item3")]
        public virtual string m_quest_work_item3 { get; set; }
        [XmlElement("quest_work_item4")]
        public virtual string m_quest_work_item4 { get; set; }

        [XmlIgnore]
        public virtual QuestItem QuestWorkItem1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem QuestWorkItem2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem QuestWorkItem3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem QuestWorkItem4 { get; set; }
        #endregion
        #region Monster drop
        [XmlElement("drop_monster_1")]
        public virtual string m_drop_monster1 { get; set; }
        [XmlElement("drop_item_1")]
        public virtual string m_drop_item1 { get; set; }
        [XmlElement("drop_prob_1")]
        public virtual byte m_drop_prob1 { get; set; } = 100;
        [XmlElement("drop_each_member_1")]
        public virtual QuestDropType m_drop_each_member1 { get; set; } = QuestDropType.OnlyOne;

        [XmlElement("drop_monster_2")]
        public virtual string m_drop_monster2 { get; set; }
        [XmlElement("drop_item_2")]
        public virtual string m_drop_item2 { get; set; }
        [XmlElement("drop_prob_2")]
        public virtual byte m_drop_prob2 { get; set; } = 100;
        [XmlElement("drop_each_member_2")]
        public virtual QuestDropType m_drop_each_member2 { get; set; } = QuestDropType.OnlyOne;

        [XmlElement("drop_monster_3")]
        public virtual string m_drop_monster3 { get; set; }
        [XmlElement("drop_item_3")]
        public virtual string m_drop_item3 { get; set; }
        [XmlElement("drop_prob_3")]
        public virtual byte m_drop_prob3 { get; set; } = 100;
        [XmlElement("drop_each_member_3")]
        public virtual QuestDropType m_drop_each_member3 { get; set; } = QuestDropType.OnlyOne;

        [XmlElement("drop_monster_4")]
        public virtual string m_drop_monster4 { get; set; }
        [XmlElement("drop_item_4")]
        public virtual string m_drop_item4 { get; set; }
        [XmlElement("drop_prob_4")]
        public virtual byte m_drop_prob4 { get; set; } = 100;
        [XmlElement("drop_each_member_4")]
        public virtual QuestDropType m_drop_each_member4 { get; set; } = QuestDropType.OnlyOne;

        [XmlIgnore]
        public virtual QuestDropItem QuestDropItem1 { get; set; }
        [XmlIgnore]
        public virtual QuestDropItem QuestDropItem2 { get; set; }
        [XmlIgnore]
        public virtual QuestDropItem QuestDropItem3 { get; set; }
        [XmlIgnore]
        public virtual QuestDropItem QuestDropItem4 { get; set; }
        #endregion
        #region Item checks
        [XmlElement("check_item1_1")]
        public virtual string m_checkItem1_1 { get; set; }
        [XmlElement("check_item1_2")]
        public virtual string m_checkItem1_2 { get; set; }
        [XmlElement("check_item1_3")]
        public virtual string m_checkItem1_3 { get; set; }
        [XmlElement("check_item1_4")]
        public virtual string m_checkItem1_4 { get; set; }

        [XmlElement("check_item2_1")]
        public virtual string m_checkItem2_1 { get; set; }
        [XmlElement("check_item2_2")]
        public virtual string m_checkItem2_2 { get; set; }
        [XmlElement("check_item2_3")]
        public virtual string m_checkItem2_3 { get; set; }
        [XmlElement("check_item2_4")]
        public virtual string m_checkItem2_4 { get; set; }

        [XmlElement("check_item3_1")]
        public virtual string m_checkItem3_1 { get; set; }
        [XmlElement("check_item3_2")]
        public virtual string m_checkItem3_2 { get; set; }
        [XmlElement("check_item3_3")]
        public virtual string m_checkItem3_3 { get; set; }
        [XmlElement("check_item3_4")]
        public virtual string m_checkItem3_4 { get; set; }

        [XmlElement("check_item4_1")]
        public virtual string m_checkItem4_1 { get; set; }
        [XmlElement("check_item4_2")]
        public virtual string m_checkItem4_2 { get; set; }
        [XmlElement("check_item4_3")]
        public virtual string m_checkItem4_3 { get; set; }
        [XmlElement("check_item4_4")]
        public virtual string m_checkItem4_4 { get; set; }

        #region CheckItemObjects
        [XmlIgnore]
        public virtual QuestItem CheckItem1_1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem1_2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem1_3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem1_4 { get; set; }

        [XmlIgnore]
        public virtual QuestItem CheckItem2_1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem2_2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem2_3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem2_4 { get; set; }

        [XmlIgnore]
        public virtual QuestItem CheckItem3_1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem3_2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem3_3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem3_4 { get; set; }

        [XmlIgnore]
        public virtual QuestItem CheckItem4_1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem4_2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem4_3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem CheckItem4_4 { get; set; }
        #endregion

        #endregion
        #region Rewards
        [XmlElement("reward_exp1")]
        public virtual long? reward_exp1 { get; set; }
        [XmlElement("reward_exp2")]
        public virtual long? reward_exp2 { get; set; }
        [XmlElement("reward_exp3")]
        public virtual long? reward_exp3 { get; set; }
        [XmlElement("reward_exp4")]
        public virtual long? reward_exp4 { get; set; }
        [XmlElement("reward_exp5")]
        public virtual long? reward_exp5 { get; set; }
        [XmlElement("reward_exp6")]
        public virtual long? reward_exp6 { get; set; }

        [XmlElement("reward_gold1")]
        public virtual long? reward_gold1 { get; set; }
        [XmlElement("reward_gold2")]
        public virtual long? reward_gold2 { get; set; }
        [XmlElement("reward_gold3")]
        public virtual long? reward_gold3 { get; set; }
        [XmlElement("reward_gold4")]
        public virtual long? reward_gold4 { get; set; }
        [XmlElement("reward_gold5")]
        public virtual long? reward_gold5 { get; set; }
        [XmlElement("reward_gold6")]
        public virtual long? reward_gold6 { get; set; }

        [XmlElement("reward_item1_1")]
        public virtual string m_rewardItem1_1 { get; set; }
        [XmlElement("reward_item1_2")]
        public virtual string m_rewardItem1_2 { get; set; }
        [XmlElement("reward_item1_3")]
        public virtual string m_rewardItem1_3 { get; set; }
        [XmlElement("reward_item1_4")]
        public virtual string m_rewardItem1_4 { get; set; }
        [XmlElement("reward_item1_5")]
        public virtual string m_rewardItem1_5 { get; set; }

        [XmlElement("reward_item2_1")]
        public virtual string m_rewardItem2_1 { get; set; }
        [XmlElement("reward_item2_2")]
        public virtual string m_rewardItem2_2 { get; set; }
        [XmlElement("reward_item2_3")]
        public virtual string m_rewardItem2_3 { get; set; }
        [XmlElement("reward_item2_4")]
        public virtual string m_rewardItem2_4 { get; set; }
        [XmlElement("reward_item2_5")]
        public virtual string m_rewardItem2_5 { get; set; }

        [XmlElement("reward_item3_1")]
        public virtual string m_rewardItem3_1 { get; set; }
        [XmlElement("reward_item3_2")]
        public virtual string m_rewardItem3_2 { get; set; }
        [XmlElement("reward_item3_3")]
        public virtual string m_rewardItem3_3 { get; set; }
        [XmlElement("reward_item3_4")]
        public virtual string m_rewardItem3_4 { get; set; }
        [XmlElement("reward_item3_5")]
        public virtual string m_rewardItem3_5 { get; set; }

        [XmlElement("reward_item4_1")]
        public virtual string m_rewardItem4_1 { get; set; }
        [XmlElement("reward_item4_2")]
        public virtual string m_rewardItem4_2 { get; set; }
        [XmlElement("reward_item4_3")]
        public virtual string m_rewardItem4_3 { get; set; }
        [XmlElement("reward_item4_4")]
        public virtual string m_rewardItem4_4 { get; set; }
        [XmlElement("reward_item4_5")]
        public virtual string m_rewardItem4_5 { get; set; }

        #region RewardItemObjects
        [XmlIgnore]
        public virtual QuestItem RewardItem1_1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem1_2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem1_3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem1_4 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem1_5 { get; set; }

        [XmlIgnore]
        public virtual QuestItem RewardItem2_1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem2_2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem2_3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem2_4 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem2_5 { get; set; }

        [XmlIgnore]
        public virtual QuestItem RewardItem3_1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem3_2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem3_3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem3_4 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem3_5 { get; set; }

        [XmlIgnore]
        public virtual QuestItem RewardItem4_1 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem4_2 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem4_3 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem4_4 { get; set; }
        [XmlIgnore]
        public virtual QuestItem RewardItem4_5 { get; set; }
        #endregion

        [XmlElement("reward_title1")]
        public virtual string RewardTitle1 { get; set; }
        [XmlElement("reward_title2")]
        public virtual string RewardTitle2 { get; set; }
        #endregion
    }
}
