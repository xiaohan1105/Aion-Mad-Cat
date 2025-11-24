using Common.Models.Enums;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.Enums;
using GameWorldServer.Model.Quests.Containers;
using GameWorldServer.Model.Titles.Services;
using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;
using QuestCore.Templates;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.Quests.Services
{
    public sealed class QuestService
    {
        public static PlayerQuestList GetJumpingQuests(uint playerId, JumpingPlayer template)
        {
            List<PlayerQuest> quests = new List<PlayerQuest>();
            JumpingEndQuest endQuestTemplate;
            JumpingAddQuest addQuestTemplate;
            QuestTemplate questTemplate;
            if (template.EndQuestSet != null)
                foreach (var questSet in template.EndQuestSet)
                {
                    endQuestTemplate = DataManager.Instance.JumpingEndQuests[questSet];
                    foreach (var quest in endQuestTemplate.EndQuestExpansions)
                    {
                        if (!DataManager.Instance.QuestTemplates.Contains(quest.EndQuest)) continue;
                        questTemplate = DataManager.Instance.QuestTemplates[quest.EndQuest];
                        quests.Add(new PlayerQuest(playerId, questTemplate.Id, QuestState.Succeed));
                    }
                }
            if (template.AddQuestSet != null)
                foreach (var questSet in template.AddQuestSet)
                {
                    addQuestTemplate = DataManager.Instance.JumpingAddQuests[questSet];
                    foreach (var quest in addQuestTemplate.AddQuestExpansions)
                    {
                        if (!DataManager.Instance.QuestTemplates.Contains(quest.AddQuest)) continue;
                        questTemplate = DataManager.Instance.QuestTemplates[quest.AddQuest];
                        quests.Add(new PlayerQuest(playerId, questTemplate.Id, QuestState.Acquired));
                    }
                }
            return new PlayerQuestList(playerId, quests);
        }
        public static bool FinishQuest(PlayerObject player, PlayerQuest quest)
        {
            if (quest == null || quest.State != QuestState.Reward)
                return false;
            EndQuest(player, quest);
            return true;
        }
        public static void EndQuest(PlayerObject player, PlayerQuest quest)
        {
            var template = quest.QuestTemplate;

            quest.State = QuestState.Succeed;
            quest.SetSection(0);
            quest.CompletedCount++;

            player.SendPacket(new SP_QuestAction(QuestAction.Steps, quest));
            player.PlayerController.UpdateWorldQuests();

            if (template.QuestWorkItem1 != null)
                ItemService.DeleteItems(player, template.QuestWorkItem1.Name, template.QuestWorkItem1.Count, ItemRemoveType.QuestComplete);
            if (template.QuestWorkItem2 != null)
                ItemService.DeleteItems(player, template.QuestWorkItem2.Name, template.QuestWorkItem2.Count, ItemRemoveType.QuestComplete);
            if (template.QuestWorkItem3 != null)
                ItemService.DeleteItems(player, template.QuestWorkItem3.Name, template.QuestWorkItem3.Count, ItemRemoveType.QuestComplete);
            if (template.QuestWorkItem4 != null)
                ItemService.DeleteItems(player, template.QuestWorkItem4.Name, template.QuestWorkItem4.Count, ItemRemoveType.QuestComplete);


            #region exp reward
            if (template.reward_exp1 != null)
                PlayerService.PlayerAddExp(player, (long)template.reward_exp1, RewardType.QuestExp);
            if (template.reward_exp2 != null)
                PlayerService.PlayerAddExp(player, (long)template.reward_exp2, RewardType.QuestExp);
            if (template.reward_exp3 != null)
                PlayerService.PlayerAddExp(player, (long)template.reward_exp3, RewardType.QuestExp);
            if (template.reward_exp4 != null)
                PlayerService.PlayerAddExp(player, (long)template.reward_exp4, RewardType.QuestExp);
            if (template.reward_exp5 != null)
                PlayerService.PlayerAddExp(player, (long)template.reward_exp5, RewardType.QuestExp);
            if (template.reward_exp6 != null)
                PlayerService.PlayerAddExp(player, (long)template.reward_exp6, RewardType.QuestExp);
            #endregion
            #region gold reward
            if (template.reward_gold1 != null)
                ItemService.AddKinah(player, (long)template.reward_gold1, ItemUpdateType.IncreaseKinahQuest);
            if (template.reward_gold2 != null)
                ItemService.AddKinah(player, (long)template.reward_gold2, ItemUpdateType.IncreaseKinahQuest);
            if (template.reward_gold3 != null)
                ItemService.AddKinah(player, (long)template.reward_gold3, ItemUpdateType.IncreaseKinahQuest);
            if (template.reward_gold4 != null)
                ItemService.AddKinah(player, (long)template.reward_gold4, ItemUpdateType.IncreaseKinahQuest);
            if (template.reward_gold5 != null)
                ItemService.AddKinah(player, (long)template.reward_gold5, ItemUpdateType.IncreaseKinahQuest);
            if (template.reward_gold6 != null)
                ItemService.AddKinah(player, (long)template.reward_gold6, ItemUpdateType.IncreaseKinahQuest);
            #endregion
            #region items reward
            if (template.RewardItem1_1 != null)
            {
                if (template.RewardItem1_1.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem1_1.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem1_1.Name, template.RewardItem1_1.Count);
            }
            if (template.RewardItem1_2 != null)
            {
                if (template.RewardItem1_2.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem1_2.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem1_2.Name, template.RewardItem1_2.Count);
            }
            if (template.RewardItem1_3 != null)
            {
                if (template.RewardItem1_3.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem1_3.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem1_3.Name, template.RewardItem1_3.Count);
            }
            if (template.RewardItem1_4 != null)
            {
                if (template.RewardItem1_4.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem1_4.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem1_4.Name, template.RewardItem1_4.Count);
            }
            if (template.RewardItem1_5 != null)
            {
                if (template.RewardItem1_5.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem1_5.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem1_5.Name, template.RewardItem1_5.Count);
            }

            if (template.RewardItem2_1 != null)
            {
                if (template.RewardItem2_1.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem2_1.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem2_1.Name, template.RewardItem2_1.Count);
            }
            if (template.RewardItem2_2 != null)
            {
                if (template.RewardItem2_2.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem2_2.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem2_2.Name, template.RewardItem2_2.Count);
            }
            if (template.RewardItem2_3 != null)
            {
                if (template.RewardItem2_3.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem2_3.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem2_3.Name, template.RewardItem2_3.Count);
            }
            if (template.RewardItem2_4 != null)
            {
                if (template.RewardItem2_4.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem2_4.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem2_4.Name, template.RewardItem2_4.Count);
            }
            if (template.RewardItem2_5 != null)
            {
                if (template.RewardItem2_5.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem2_5.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem2_5.Name, template.RewardItem2_5.Count);
            }

            if (template.RewardItem3_1 != null)
            {
                if (template.RewardItem3_1.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem3_1.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem3_1.Name, template.RewardItem3_1.Count);
            }
            if (template.RewardItem3_2 != null)
            {
                if (template.RewardItem3_2.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem3_2.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem3_2.Name, template.RewardItem3_2.Count);
            }
            if (template.RewardItem3_3 != null)
            {
                if (template.RewardItem3_3.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem3_3.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem3_3.Name, template.RewardItem3_3.Count);
            }
            if (template.RewardItem3_4 != null)
            {
                if (template.RewardItem3_4.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem3_4.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem3_4.Name, template.RewardItem3_4.Count);
            }
            if (template.RewardItem3_5 != null)
            {
                if (template.RewardItem3_5.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem3_5.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem3_5.Name, template.RewardItem3_5.Count);
            }

            if (template.RewardItem4_1 != null)
            {
                if (template.RewardItem4_1.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem4_1.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem4_1.Name, template.RewardItem4_1.Count);
            }
            if (template.RewardItem4_2 != null)
            {
                if (template.RewardItem4_2.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem4_2.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem4_2.Name, template.RewardItem4_2.Count);
            }
            if (template.RewardItem4_3 != null)
            {
                if (template.RewardItem4_3.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem4_3.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem4_3.Name, template.RewardItem4_3.Count);
            }
            if (template.RewardItem4_4 != null)
            {
                if (template.RewardItem4_4.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem4_4.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem4_4.Name, template.RewardItem4_4.Count);
            }
            if (template.RewardItem4_5 != null)
            {
                if (template.RewardItem4_5.Name.StartsWith("%"))
                {
                    var random = DataManager.Instance.QuestRandomRewardTemplates.GetReward(template.RewardItem4_5.Name);
                    if (random != null)
                        ItemService.AddNewItem(player, random.ItemName, random.ItemCount);
                }
                else ItemService.AddNewItem(player, template.RewardItem4_5.Name, template.RewardItem4_5.Count);
            }
            #endregion
            #region Titles
            if (template.RewardTitle1 != null)
                TitleService.AddTitle(player, template.RewardTitle1, true);
            #endregion
        }
        public static bool StartQuest(PlayerObject player, int questId, int sections = 0)
        {
            if (!CheckStartConditions(player, questId))
                return false;

            PlayerQuest newQuest;
            if (player.QuestList.Contains(questId))
            {
                newQuest = player.QuestList[questId];
                newQuest.State = QuestState.Acquired;
            }
            else
            {
                newQuest = new PlayerQuest(player.ObjectId, questId, QuestState.Acquired, sections);
                player.QuestList.Add(newQuest);
            }
            player.SendPacket(new SP_QuestAction(QuestAction.Accept, newQuest));
            player.PlayerController.UpdateWorldQuests();

            return true;
        }
        public static bool RemoveQuest(PlayerObject player, int questId)
        {
            if (!player.QuestList.Contains(questId))
                return false;
            PlayerQuest removedQuest;
            if (player.QuestList.Remove(questId, out removedQuest))
            {
                player.SendPacket(new SP_QuestAction(QuestAction.Delete, removedQuest));
                player.PlayerController.UpdateWorldQuests();
                return true;
            }

            return false;
        }
        public static bool CheckStartConditions(PlayerObject player, int questId)
        {
            var template = DataManager.Instance.QuestTemplates.GetData(questId);

            if (template.RacePermitted.Count > 0 && !template.RacePermitted.Contains(player.Race))
                return false;

            if (template.ClassPermitted.Count > 0 && !template.ClassPermitted.Contains(player.PlayerClass))
                return false;

            if (template.GenderPermitted != Gender.All && template.GenderPermitted != player.Gender)
                return false;

            if (template.TitleCond != null && !player.Titles.Contains(template.TitleCond))
                return false;

            if (template.WorldPermitteds != null && !Array.Exists(template.WorldPermitteds, w => w == player.WorldPosition.WorldId))
                return false;

            short levelDiff = (short)(template.MinlevelPermitted - player.Level);
            if (levelDiff >= 2 && template.MinlevelPermitted != 999)
                return false;

            if (template.MaxlevelPermitted != 0 && player.Level > template.MaxlevelPermitted)
                return false;

            string[] splitted;
            QuestTemplate condTemplate = null;
            if (template.FinishedQuestCond1 != null)
            {
                splitted = template.FinishedQuestCond1.Split(',');
                foreach (var questName in splitted)
                {
                    condTemplate = DataManager.Instance.QuestTemplates[questName];

                    if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond1Count))
                        return false;
                }
            }

            condTemplate = null;
            if (template.FinishedQuestCond2 != null)
            {
                splitted = template.FinishedQuestCond2.Split(',');
                foreach (var questName in splitted)
                {
                    condTemplate = DataManager.Instance.QuestTemplates[questName];

                    if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond2Count))
                        return false;
                }
            }

            if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond2Count))
                return false;

            condTemplate = null;
            if (template.FinishedQuestCond3 != null)
            {
                splitted = template.FinishedQuestCond3.Split(',');
                foreach (var questName in splitted)
                {
                    condTemplate = DataManager.Instance.QuestTemplates[questName];

                    if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond3Count))
                        return false;
                }
            }

            if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond3Count))
                return false;

            condTemplate = null;
            if (template.FinishedQuestCond4 != null)
            {
                splitted = template.FinishedQuestCond4.Split(',');
                foreach (var questName in splitted)
                {
                    condTemplate = DataManager.Instance.QuestTemplates[questName];

                    if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond4Count))
                        return false;
                }
            }

            if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond4Count))
                return false;

            condTemplate = null;
            if (template.FinishedQuestCond5 != null)
            {
                splitted = template.FinishedQuestCond5.Split(',');
                foreach (var questName in splitted)
                {
                    condTemplate = DataManager.Instance.QuestTemplates[questName];

                    if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond5Count))
                        return false;
                }
            }

            if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond5Count))
                return false;

            condTemplate = null;
            if (template.FinishedQuestCond6 != null)
            {
                splitted = template.FinishedQuestCond6.Split(',');
                foreach (var questName in splitted)
                {
                    condTemplate = DataManager.Instance.QuestTemplates[questName];

                    if (condTemplate != null && (!player.QuestList.Contains(condTemplate.Id) || player.QuestList[condTemplate.Id].State != QuestState.Succeed || player.QuestList[condTemplate.Id].CompletedCount < condTemplate.FinishedQuestCond6Count))
                        return false;
                }
            }

            if (player.QuestList.Contains(questId))
            {
                var quest = player.QuestList[questId];
                if (quest.State != QuestState.None && (quest.State == QuestState.Locked || !quest.CanRepeat()))
                    return false;
            }

            return true;
        }
        public static bool CheckCollectItems(PlayerObject player, int questId)
        {
            if (!player.QuestList.Contains(questId))
                return false;

            var questTemplate = DataManager.Instance.QuestTemplates[questId];

            if (player.Inventory.GetCount(questTemplate.CheckItem1_1?.Name ?? string.Empty) < (questTemplate.CheckItem1_1?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem1_2?.Name ?? string.Empty) < (questTemplate.CheckItem1_2?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem1_3?.Name ?? string.Empty) < (questTemplate.CheckItem1_3?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem1_4?.Name ?? string.Empty) < (questTemplate.CheckItem1_4?.Count ?? 0)) return false;

            if (player.Inventory.GetCount(questTemplate.CheckItem2_1?.Name ?? string.Empty) < (questTemplate.CheckItem2_1?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem2_2?.Name ?? string.Empty) < (questTemplate.CheckItem2_2?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem2_3?.Name ?? string.Empty) < (questTemplate.CheckItem2_3?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem2_4?.Name ?? string.Empty) < (questTemplate.CheckItem2_4?.Count ?? 0)) return false;

            if (player.Inventory.GetCount(questTemplate.CheckItem3_1?.Name ?? string.Empty) < (questTemplate.CheckItem3_1?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem3_2?.Name ?? string.Empty) < (questTemplate.CheckItem3_2?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem3_3?.Name ?? string.Empty) < (questTemplate.CheckItem3_3?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem3_4?.Name ?? string.Empty) < (questTemplate.CheckItem3_4?.Count ?? 0)) return false;

            if (player.Inventory.GetCount(questTemplate.CheckItem4_1?.Name ?? string.Empty) < (questTemplate.CheckItem4_1?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem4_2?.Name ?? string.Empty) < (questTemplate.CheckItem4_2?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem4_3?.Name ?? string.Empty) < (questTemplate.CheckItem4_3?.Count ?? 0)) return false;
            if (player.Inventory.GetCount(questTemplate.CheckItem4_4?.Name ?? string.Empty) < (questTemplate.CheckItem4_4?.Count ?? 0)) return false;
            
            return true;
        }
    }
}
