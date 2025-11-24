using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Dialogs.Templates;
using GameWorldServer.Model.Quests.Services;
using GameWorldServer.Model.Recipes.Services;
using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;
using QuestCore.Templates.Patterns.Combines.Events;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Combines.Events
{
    public class OnHyperlinkClickedCombine : OnHyperlinkClickedCo
    {
        public override bool DoPatterns(params object[] objects)
        {
            QuestEnv env = (QuestEnv)objects[0];
            HyperLink link = env.HyperLink;
            switch (link.Id)//TODO Clear switch
            {
                case 31://HACTION_QUEST_SELECT
                    if (env.Owner.Target != null)
                    {
                        if (env.Owner.Target.Name == AcquiredNpc)
                        {
                            if (env.PlayerQuest == null || env.PlayerQuest.State == QuestState.None)
                            {
                                env.Owner.ShowHtmlPage(4, m_questAiPattern.Id, env.Owner.Target);//ask_quest_accept
                                return true;
                            }
                        }
                        if (env.Owner.Target.Name == RewardNpc)
                        {
                            if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                            {
                                if (QuestService.CheckCollectItems(env.Owner, env.PlayerQuest.Id))
                                {
                                    env.PlayerQuest.State = QuestState.Reward;
                                    env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                                    env.Owner.ShowHtmlPage(5, m_questAiPattern.Id, env.Owner.Target);//select_quest_reward1
                                    return true;
                                }
                                else
                                {
                                    env.Owner.ShowHtmlPage(10);//select_quest
                                    return true;
                                }
                            }
                        }
                    }
                    break;
                case 1002://HACTION_QUEST_ACCEPT_1
                    if (QuestService.StartQuest(env.Owner, m_questAiPattern.Id))
                    {
                        GiveItem(env.Owner);
                        GiveRecipe(env.Owner);
                    }
                    env.Owner.ShowHtmlPage(0);//HTML_PAGE_NULL
                    return true;
                case 39://HACTION_CHECK_USER_HAS_QUEST_ITEM
                    if (env.Owner.Target != null)
                    {
                        if (env.Owner.Target.Name == RewardNpc)
                        {
                            if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                            {
                                if (QuestService.CheckCollectItems(env.Owner, env.PlayerQuest.Id))
                                {
                                    env.PlayerQuest.State = QuestState.Reward;
                                    env.PlayerQuest.SetSection(env.PlayerQuest.GetSection(0) + 1);
                                    env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                                    env.Owner.ShowHtmlPage(5, m_questAiPattern.Id, env.Owner.Target);//select_quest_reward1
                                    return true;
                                }
                                else
                                {
                                    env.Owner.ShowHtmlPage(2716, m_questAiPattern.Id, env.Owner.Target);//select6
                                    return true;
                                }
                            }
                        }
                    }
                    break;
                case 20002://HACTION_CHECK_USER_HAS_QUEST_ITEM_SIMPLE
                    if (env.Owner.Target != null)
                    {
                        if (env.Owner.Target.Name == RewardNpc)
                        {
                            if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                            {
                                if (QuestService.CheckCollectItems(env.Owner, env.PlayerQuest.Id))
                                {
                                    env.PlayerQuest.State = QuestState.Reward;
                                    env.PlayerQuest.SetSection(env.PlayerQuest.GetSection(0) + 1);
                                    env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                                    env.Owner.ShowHtmlPage(5, m_questAiPattern.Id, env.Owner.Target);//select_quest_reward1
                                    return true;
                                }
                                else
                                {
                                    env.Owner.ShowHtmlPage(0);//HTML_PAGE_NULL
                                    return true;
                                }
                            }
                        }
                    }
                    break;
                case 1009://HACTION_SELECT_QUEST_REWARD
                    if (env.Owner.Target != null)
                    {
                        if (env.Owner.Target.Name == RewardNpc)
                        {
                            if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                            {
                                env.PlayerQuest.State = QuestState.Reward;
                                env.PlayerQuest.SetSection(env.PlayerQuest.GetSection(0) + 1);
                                env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                                env.Owner.ShowHtmlPage(5, m_questAiPattern.Id, env.Owner.Target);//select_quest_reward1
                                return true;
                            }
                        }
                    }
                    break;
                case 23://HACTION_SELECTED_QUEST_NOREWARD
                    if (env.Owner.Target != null)
                    {
                        if (env.Owner.Target.Name == RewardNpc)
                        {
                            if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Reward)
                            {
                                QuestService.FinishQuest(env.Owner, env.PlayerQuest);
                                RemoveRecipe(env.Owner);
                                env.Owner.ShowHtmlPage(0);//HTML_PAGE_NULL
                                return true;
                            }
                        }
                    }
                    break;
            }
            return false;
        }
        protected void GiveItem(PlayerObject player)
        {
            foreach (var item in GiveItems)
            {
                ItemService.AddNewItem(player, item.Item.Name, item.Item.Count, null, 0, NewItemType.QuestWorkItem);
            }
        }
        protected void GiveRecipe(PlayerObject player)
        {
            RecipeService.AddRecipe(player, RecipeName);
        }
        protected void RemoveRecipe(PlayerObject player)
        {
            RecipeService.RemoveRecipe(player, RecipeName);
        }
    }
}
