using Common.Utilities;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Dialogs.Templates;
using GameWorldServer.Model.Quests.Services;
using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.Talk.Events;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Talk.Events
{
    public class OnHyperlinkClickedTalk : OnHyperlinkClickedT
    {
        public override bool DoPatterns(params object[] objects)
        {
            QuestEnv env = (QuestEnv)objects[0];
            HyperLink link = env.HyperLink;
            switch (link.Id)
            {
                case 31://HACTION_QUEST_SELECT
                    if (env.Owner.Target != null)
                    {
                        if (env.Owner.Target.Name == AcquiredNpc)
                        {
                            if (env.PlayerQuest == null || env.PlayerQuest.State == QuestState.None)
                            {
                                env.Owner.ShowHtmlPage(1011, m_questAiPattern.Id, env.Owner.Target);//select1
                                return true;
                            }
                        }
                        if (TalkNpcs != null && env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                        {
                            int sectionVal = env.PlayerQuest.GetSection(0);
                            if (TalkNpcs.Length > sectionVal)
                            {
                                if (env.Owner.Target.Name == TalkNpcs[sectionVal].Name)
                                {
                                    short htmlPageId = 1352;//select2
                                    switch (sectionVal)
                                    {
                                        case 1:
                                            htmlPageId = 1693;//select3
                                            break;
                                        case 2:
                                            htmlPageId = 2034;//select4
                                            break;
                                        default:
                                            break;
                                    }
                                    env.Owner.ShowHtmlPage(htmlPageId, m_questAiPattern.Id,  env.Owner.Target);//select2-4
                                    return true;
                                }
                            }
                        }
                        if (env.Owner.Target.Name == RewardNpc)
                        {
                            if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                            {
                                 env.Owner.ShowHtmlPage(2375, m_questAiPattern.Id,  env.Owner.Target);//select5
                                return true;
                            }
                        }
                    }
                    break;
                case 1002://HACTION_QUEST_ACCEPT_1
                    if (QuestService.StartQuest(env.Owner, m_questAiPattern.Id))
                        GiveItem(env.Owner, 0);
                    env.Owner.ShowHtmlPage(1003, m_questAiPattern.Id,  env.Owner.Target);//quest_accept_1
                    return true;
                case 20000://HACTION_QUEST_ACCEPT_SIMPLE
                    if(QuestService.StartQuest(env.Owner, m_questAiPattern.Id))
                        GiveItem(env.Owner, 0);
                    env.Owner.ShowHtmlPage(0);//HTML_PAGE_NULL
                    return true;
                case 39://HACTION_CHECK_USER_HAS_QUEST_ITEM
                    if (ItemCheck &&  env.Owner.Target != null)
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
                                    env.Owner.ShowHtmlPage(5, m_questAiPattern.Id,  env.Owner.Target);//select_quest_reward1
                                    return true;
                                }
                                else
                                {
                                    env.Owner.ShowHtmlPage(2716, m_questAiPattern.Id,  env.Owner.Target);//select6
                                    return true;
                                }
                            }
                        }
                    }
                    break;
                case 20002://HACTION_CHECK_USER_HAS_QUEST_ITEM_SIMPLE
                    if (ItemCheck &&  env.Owner.Target != null)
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
                                    env.Owner.ShowHtmlPage(5, m_questAiPattern.Id,  env.Owner.Target);//select_quest_reward1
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
                                env.Owner.ShowHtmlPage(5, m_questAiPattern.Id,  env.Owner.Target);//select_quest_reward1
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
                                env.Owner.ShowHtmlPage(0);//HTML_PAGE_NULL
                                return true;
                            }
                        }
                    }
                    break;
                default:
                    if(link.Id >= 10000 && link.Id <= 10254)
                    {
                        int sectionVal = env.PlayerQuest.GetSection(0);
                        if (env.Owner.Target != null && TalkNpcs.Length > sectionVal)
                        {
                            if (env.Owner.Target.Name == TalkNpcs[sectionVal].Name)
                            {
                                if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                                {
                                    env.PlayerQuest.SetSection(link.Id - 10000 + 1, 0);
                                    env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                                    GiveItem(env.Owner, env.PlayerQuest.GetSection(0));
                                    RemoveItem(env.Owner, env.PlayerQuest.GetSection(0) - 1);
                                    env.Owner.ShowHtmlPage(0);//HTML_PAGE_NULL
                                    return true;
                                }
                            }
                        }
                    }
                    break;
            }
            return false;
        }
        protected void GiveItem(PlayerObject player, int sectionValue)
        {
            if (GiveItems != null && GiveItems.Length > sectionValue && GiveItems[sectionValue] != null)
                ItemService.AddNewItem(player, GiveItems[sectionValue].Item.Name, GiveItems[sectionValue].Item.Count, null, 0, NewItemType.QuestWorkItem);
        }
        protected void RemoveItem(PlayerObject player, int sectionValue)
        {
            if (RemoveItems != null && RemoveItems.Length > sectionValue && RemoveItems[sectionValue] != null)
                ItemService.DeleteItems(player, RemoveItems[sectionValue].Item.Name, RemoveItems[sectionValue].Item.Count, ItemRemoveType.QuestComplete);
        }
    }
}
