using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using QuestCore.Templates;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates
{
    public class GameQuestTemplate : QuestTemplate
    {
        [XmlIgnore]
        public List<PlayerClass> ClassPermitted;
        [XmlIgnore]
        public List<Race> RacePermitted;
        [XmlIgnore]
        public int[] WorldPermitteds;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Category2 = Utility.Normalize(Category2);
            ClassPermitted = new List<PlayerClass>();
            RacePermitted = new List<Race>();
            if (m_class_permitted != null)
            {
                var classes = m_class_permitted.Replace("elementallist", "elementalist").Split(' ');
                foreach (var @class in classes)
                {
                    ClassPermitted.Add(Enum.Parse<PlayerClass>(@class, true));
                }
            }
            if (m_race_permitted != null)
            {
                var races = m_race_permitted.Replace("_", "").Split(' ');
                foreach (var race in races)
                {
                    RacePermitted.Add(Enum.Parse<Race>(race, true));
                }
            }
            if (m_worldPermitted != null)
            {
                WorldPermitteds = Array.ConvertAll(m_worldPermitted.Replace(" ", null).Split(","), int.Parse);
            }
            FinishedQuestCond1 = Utility.Normalize(FinishedQuestCond1);
            FinishedQuestCond2 = Utility.Normalize(FinishedQuestCond2);
            FinishedQuestCond3 = Utility.Normalize(FinishedQuestCond3);
            FinishedQuestCond4 = Utility.Normalize(FinishedQuestCond4);
            FinishedQuestCond5 = Utility.Normalize(FinishedQuestCond5);
            FinishedQuestCond6 = Utility.Normalize(FinishedQuestCond6);

            m_quest_work_item1 = Utility.Normalize(m_quest_work_item1);
            m_quest_work_item2 = Utility.Normalize(m_quest_work_item2);
            m_quest_work_item3 = Utility.Normalize(m_quest_work_item3);
            m_quest_work_item4 = Utility.Normalize(m_quest_work_item4);

            m_checkItem1_1 = Utility.Normalize(m_checkItem1_1);
            m_checkItem1_2 = Utility.Normalize(m_checkItem1_2);
            m_checkItem1_3 = Utility.Normalize(m_checkItem1_3);
            m_checkItem1_4 = Utility.Normalize(m_checkItem1_4);

            m_checkItem2_1 = Utility.Normalize(m_checkItem2_1);
            m_checkItem2_2 = Utility.Normalize(m_checkItem2_2);
            m_checkItem2_3 = Utility.Normalize(m_checkItem2_3);
            m_checkItem2_4 = Utility.Normalize(m_checkItem2_4);

            m_checkItem3_1 = Utility.Normalize(m_checkItem3_1);
            m_checkItem3_2 = Utility.Normalize(m_checkItem3_2);
            m_checkItem3_3 = Utility.Normalize(m_checkItem3_3);
            m_checkItem3_4 = Utility.Normalize(m_checkItem3_4);

            m_checkItem4_1 = Utility.Normalize(m_checkItem4_1);
            m_checkItem4_2 = Utility.Normalize(m_checkItem4_2);
            m_checkItem4_3 = Utility.Normalize(m_checkItem4_3);
            m_checkItem4_4 = Utility.Normalize(m_checkItem4_4);

            m_rewardItem1_1 = Utility.Normalize(m_rewardItem1_1);
            m_rewardItem1_2 = Utility.Normalize(m_rewardItem1_2);
            m_rewardItem1_3 = Utility.Normalize(m_rewardItem1_3);
            m_rewardItem1_4 = Utility.Normalize(m_rewardItem1_4);
            m_rewardItem1_5 = Utility.Normalize(m_rewardItem1_5);

            m_rewardItem2_1 = Utility.Normalize(m_rewardItem2_1);
            m_rewardItem2_2 = Utility.Normalize(m_rewardItem2_2);
            m_rewardItem2_3 = Utility.Normalize(m_rewardItem2_3);
            m_rewardItem2_4 = Utility.Normalize(m_rewardItem2_4);
            m_rewardItem2_5 = Utility.Normalize(m_rewardItem2_5);

            m_rewardItem3_1 = Utility.Normalize(m_rewardItem3_1);
            m_rewardItem3_2 = Utility.Normalize(m_rewardItem3_2);
            m_rewardItem3_3 = Utility.Normalize(m_rewardItem3_3);
            m_rewardItem3_4 = Utility.Normalize(m_rewardItem3_4);
            m_rewardItem3_5 = Utility.Normalize(m_rewardItem3_5);

            m_rewardItem4_1 = Utility.Normalize(m_rewardItem4_1);
            m_rewardItem4_2 = Utility.Normalize(m_rewardItem4_2);
            m_rewardItem4_3 = Utility.Normalize(m_rewardItem4_3);
            m_rewardItem4_4 = Utility.Normalize(m_rewardItem4_4);
            m_rewardItem4_5 = Utility.Normalize(m_rewardItem4_5);

            string[] questSplitStr;

            if (FinishedQuestCond1 != null)
            {
                questSplitStr = FinishedQuestCond1.Split(':');
                FinishedQuestCond1 = questSplitStr[0];
                FinishedQuestCond1Count = questSplitStr.Length > 1 ? byte.Parse(questSplitStr[1]) : (byte)1;
            }
            if (FinishedQuestCond2 != null)
            {
                questSplitStr = FinishedQuestCond2.Split(':');
                FinishedQuestCond2 = questSplitStr[0];
                FinishedQuestCond2Count = questSplitStr.Length > 1 ? byte.Parse(questSplitStr[1]) : (byte)1;
            }
            if (FinishedQuestCond3 != null)
            {
                questSplitStr = FinishedQuestCond3.Split(':');
                FinishedQuestCond3 = questSplitStr[0];
                FinishedQuestCond3Count = questSplitStr.Length > 1 ? byte.Parse(questSplitStr[1]) : (byte)1;
            }
            if (FinishedQuestCond4 != null)
            {
                questSplitStr = FinishedQuestCond4.Split(':');
                FinishedQuestCond4 = questSplitStr[0];
                FinishedQuestCond4Count = questSplitStr.Length > 1 ? byte.Parse(questSplitStr[1]) : (byte)1;
            }
            if (FinishedQuestCond5 != null)
            {
                questSplitStr = FinishedQuestCond5.Split(':');
                FinishedQuestCond5 = questSplitStr[0];
                FinishedQuestCond5Count = questSplitStr.Length > 1 ? byte.Parse(questSplitStr[1]) : (byte)1;
            }
            if (FinishedQuestCond6 != null)
            {
                questSplitStr = FinishedQuestCond6.Split(':');
                FinishedQuestCond6 = questSplitStr[0];
                FinishedQuestCond6Count = questSplitStr.Length > 1 ? byte.Parse(questSplitStr[1]) : (byte)1;
            }

            if (m_quest_work_item1 != null)
            {
                questSplitStr = m_quest_work_item1.Split(' ');
                QuestWorkItem1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_quest_work_item2 != null)
            {
                questSplitStr = m_quest_work_item2.Split(' ');
                QuestWorkItem2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_quest_work_item3 != null)
            {
                questSplitStr = m_quest_work_item3.Split(' ');
                QuestWorkItem3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_quest_work_item4 != null)
            {
                questSplitStr = m_quest_work_item4.Split(' ');
                QuestWorkItem4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }

            if (m_checkItem1_1 != null)
            {
                questSplitStr = m_checkItem1_1.Split(' ');
                CheckItem1_1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem1_2 != null)
            {
                questSplitStr = m_checkItem1_2.Split(' ');
                CheckItem1_2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem1_3 != null)
            {
                questSplitStr = m_checkItem1_3.Split(' ');
                CheckItem1_3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem1_4 != null)
            {
                questSplitStr = m_checkItem1_4.Split(' ');
                CheckItem1_4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }

            if (m_checkItem2_1 != null)
            {
                questSplitStr = m_checkItem2_1.Split(' ');
                CheckItem2_1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem2_2 != null)
            {
                questSplitStr = m_checkItem2_2.Split(' ');
                CheckItem2_2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem2_3 != null)
            {
                questSplitStr = m_checkItem2_3.Split(' ');
                CheckItem2_3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem2_4 != null)
            {
                questSplitStr = m_checkItem2_4.Split(' ');
                CheckItem2_4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }

            if (m_checkItem3_1 != null)
            {
                questSplitStr = m_checkItem3_1.Split(' ');
                CheckItem3_1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem3_2 != null)
            {
                questSplitStr = m_checkItem3_2.Split(' ');
                CheckItem3_2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem3_3 != null)
            {
                questSplitStr = m_checkItem3_3.Split(' ');
                CheckItem3_3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem3_4 != null)
            {
                questSplitStr = m_checkItem3_4.Split(' ');
                CheckItem3_4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }

            if (m_checkItem4_1 != null)
            {
                questSplitStr = m_checkItem4_1.Split(' ');
                CheckItem4_1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem4_2 != null)
            {
                questSplitStr = m_checkItem4_2.Split(' ');
                CheckItem4_2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem4_3 != null)
            {
                questSplitStr = m_checkItem4_3.Split(' ');
                CheckItem4_3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_checkItem4_4 != null)
            {
                questSplitStr = m_checkItem4_4.Split(' ');
                CheckItem4_4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }

            if (m_rewardItem1_1 != null)
            {
                questSplitStr = m_rewardItem1_1.Split(' ');
                RewardItem1_1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem1_2 != null)
            {
                questSplitStr = m_rewardItem1_2.Split(' ');
                RewardItem1_2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem1_3 != null)
            {
                questSplitStr = m_rewardItem1_3.Split(' ');
                RewardItem1_3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem1_4 != null)
            {
                questSplitStr = m_rewardItem1_4.Split(' ');
                RewardItem1_4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem1_5 != null)
            {
                questSplitStr = m_rewardItem1_5.Split(' ');
                RewardItem1_5 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }

            if (m_rewardItem2_1 != null)
            {
                questSplitStr = m_rewardItem2_1.Split(' ');
                RewardItem2_1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem2_2 != null)
            {
                questSplitStr = m_rewardItem2_2.Split(' ');
                RewardItem2_2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem2_3 != null)
            {
                questSplitStr = m_rewardItem2_3.Split(' ');
                RewardItem2_3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem2_4 != null)
            {
                questSplitStr = m_rewardItem2_4.Split(' ');
                RewardItem2_4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem2_5 != null)
            {
                questSplitStr = m_rewardItem2_5.Split(' ');
                RewardItem2_5 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }

            if (m_rewardItem3_1 != null)
            {
                questSplitStr = m_rewardItem3_1.Split(' ');
                RewardItem3_1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem3_2 != null)
            {
                questSplitStr = m_rewardItem3_2.Split(' ');
                RewardItem3_2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem3_3 != null)
            {
                questSplitStr = m_rewardItem3_3.Split(' ');
                RewardItem3_3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem3_4 != null)
            {
                questSplitStr = m_rewardItem3_4.Split(' ');
                RewardItem3_4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem3_5 != null)
            {
                questSplitStr = m_rewardItem3_5.Split(' ');
                RewardItem3_5 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }

            if (m_rewardItem4_1 != null)
            {
                questSplitStr = m_rewardItem4_1.Split(' ');
                RewardItem4_1 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem4_2 != null)
            {
                questSplitStr = m_rewardItem4_2.Split(' ');
                RewardItem4_2 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem4_3 != null)
            {
                questSplitStr = m_rewardItem4_3.Split(' ');
                RewardItem4_3 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem4_4 != null)
            {
                questSplitStr = m_rewardItem4_4.Split(' ');
                RewardItem4_4 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
            if (m_rewardItem4_5 != null)
            {
                questSplitStr = m_rewardItem4_5.Split(' ');
                RewardItem4_5 = new QuestItem(questSplitStr[0], questSplitStr.Length > 1 ? long.Parse(questSplitStr[1]) : 1);
            }
        }
    }
}
