using Common.Utilities;
using GameWorldServer.Model.Dialogs.Templates;
using GameWorldServer.Model.Quests.Services;
using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.CollectItems.Events;

namespace GameWorldServer.Model.Quests.Templates.Patterns.CollectItems.Events
{
    public class OnHyperlinkClickedCollectItem : OnHyperlinkClickedCi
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
                                env.Owner.ShowHtmlPage(1011, m_questAiPattern.Id);//select1
                                return true;
                            }
                        }
                        if (env.Owner.Target.Name == RewardNpc)
                        {
                            if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                            {
                                env.Owner.ShowHtmlPage(2375, m_questAiPattern.Id);//select5
                                return true;
                            }
                        }
                    }
                    break;
                case 39://HACTION_CHECK_USER_HAS_QUEST_ITEM
                    if (env.Owner.Target != null)
                    {
                        if (env.Owner.Target.Name == RewardNpc)
                        {
                            if (env.PlayerQuest != null && env.PlayerQuest.State == QuestState.Acquired)
                            {
                                if (QuestService.CheckCollectItems(env.Owner, m_questAiPattern.Id))
                                {
                                    env.PlayerQuest.State = QuestState.Reward;
                                    env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                                    env.Owner.ShowHtmlPage(5, m_questAiPattern.Id);//select_quest_reward1
                                    return true;
                                }
                                else
                                {
                                    env.Owner.ShowHtmlPage(2716, m_questAiPattern.Id);//select6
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
                                if (QuestService.CheckCollectItems(env.Owner, m_questAiPattern.Id))
                                {
                                    env.PlayerQuest.State = QuestState.Reward;
                                    env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                                    env.Owner.ShowHtmlPage(5, m_questAiPattern.Id);//select_quest_reward1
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
                    break;
            }
            return false;
        }
    }
}
