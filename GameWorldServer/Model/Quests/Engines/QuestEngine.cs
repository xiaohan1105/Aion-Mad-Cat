using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Dialogs.Templates;
using GameWorldServer.Model.Quests.Enums;
using QuestCore.Templates.Conditions;
using QuestCore.Templates.Events;
using QuestCore.Templates.Patterns.CollectItems.Events;
using QuestCore.Templates.Patterns.Combines.Events;
using QuestCore.Templates.Patterns.Hunt.Events;
using QuestCore.Templates.Patterns.Talk.Events;
using QuestCore.Templates.Patterns.UseItem.Events;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Quests.Engines
{
    [Startup(StartupType.World)]
    public class QuestEngine : Singleton<QuestEngine>, IStartup
    {
        protected List<AOnEvent> m_onLevelUpEvents;
        protected Dictionary<string, HashSet<AOnEvent>> m_onKilledNpcEvents;
        protected Dictionary<string, HashSet<int>> m_questsForNpc;
        protected Dictionary<string, int> m_questsForUseItem;
        protected Dictionary<string, HashSet<int>> m_questsForDrop;
        public void Initialize()
        {
            Log.Info($"Initialize QuestEngine");
            m_onLevelUpEvents = new List<AOnEvent>();
            m_onKilledNpcEvents = new Dictionary<string, HashSet<AOnEvent>>();
            m_questsForNpc = new Dictionary<string, HashSet<int>>();
            m_questsForUseItem = new Dictionary<string, int>();
            m_questsForDrop = new Dictionary<string, HashSet<int>>();

            foreach (var pattern in DataManager.Instance.QuestAiPatterns.Values)
            {
                if (pattern.EventHandlers.OnLevelUpEvent != null)
                {
                    m_onLevelUpEvents.Add(pattern.EventHandlers.OnLevelUpEvent);
                }
                if (pattern.EventHandlers.OnKilledNpcEvent != null)
                {
                    foreach (var eventPattern in pattern.EventHandlers.OnKilledNpcEvent.EventPatterns)
                    {
                        foreach (var condition in eventPattern.Conditions)
                        {
                            if (condition is IsKilled)
                            {
                                foreach (var npcName in ((IsKilled)condition).WhoNames)
                                {
                                    if (!m_onKilledNpcEvents.ContainsKey(npcName))
                                        m_onKilledNpcEvents.Add(npcName, new HashSet<AOnEvent>());

                                    m_onKilledNpcEvents[npcName].Add(pattern.EventHandlers.OnKilledNpcEvent);
                                }
                            }
                        }
                    }
                    if (pattern.EventHandlers.OnKilledNpcEvent is OnKilledNpcH)
                    {
                        var hunt = (OnKilledNpcH)pattern.EventHandlers.OnKilledNpcEvent;
                        foreach (var killNpcGroup in hunt.KillNpcsGroups)
                        {
                            foreach (var npcName in killNpcGroup.KillNpcs)
                            {
                                if (!m_onKilledNpcEvents.ContainsKey(npcName))
                                    m_onKilledNpcEvents.Add(npcName, new HashSet<AOnEvent>());

                                m_onKilledNpcEvents[npcName].Add(pattern.EventHandlers.OnKilledNpcEvent);
                            }
                        }
                    }
                }
                if (pattern.EventHandlers.OnHyperlinkClickedEvent != null)
                {
                    foreach (var eventPattern in pattern.EventHandlers.OnHyperlinkClickedEvent.EventPatterns)
                    {
                        foreach (var condition in eventPattern.Conditions)
                        {
                            if(condition is IsTarget)
                            {
                                if (!m_questsForNpc.ContainsKey(((IsTarget)condition).WhoName))
                                    m_questsForNpc.Add(((IsTarget)condition).WhoName, new HashSet<int>());

                                m_questsForNpc[((IsTarget)condition).WhoName].Add(pattern.Id);
                            }
                        }
                    }
                    if (pattern.EventHandlers.OnHyperlinkClickedEvent is OnHyperlinkClickedH)
                    {
                        var hunt = (OnHyperlinkClickedH)pattern.EventHandlers.OnHyperlinkClickedEvent;
                        if (!m_questsForNpc.ContainsKey(hunt.AcquiredNpc))
                            m_questsForNpc.Add(hunt.AcquiredNpc, new HashSet<int>());

                        m_questsForNpc[hunt.AcquiredNpc].Add(pattern.Id);
                        if (hunt.AcquiredNpc != hunt.RewardNpc)
                        {
                            if (!m_questsForNpc.ContainsKey(hunt.RewardNpc))
                                m_questsForNpc.Add(hunt.RewardNpc, new HashSet<int>());

                            m_questsForNpc[hunt.RewardNpc].Add(pattern.Id);
                        }
                    }
                    if (pattern.EventHandlers.OnHyperlinkClickedEvent is OnHyperlinkClickedCi)
                    {
                        var ci = (OnHyperlinkClickedCi)pattern.EventHandlers.OnHyperlinkClickedEvent;
                        if (!m_questsForNpc.ContainsKey(ci.AcquiredNpc))
                            m_questsForNpc.Add(ci.AcquiredNpc, new HashSet<int>());

                        m_questsForNpc[ci.AcquiredNpc].Add(pattern.Id);
                        if (ci.AcquiredNpc != ci.RewardNpc)
                        {
                            if (!m_questsForNpc.ContainsKey(ci.RewardNpc))
                                m_questsForNpc.Add(ci.RewardNpc, new HashSet<int>());

                            m_questsForNpc[ci.RewardNpc].Add(pattern.Id);
                        }
                    }
                    if (pattern.EventHandlers.OnHyperlinkClickedEvent is OnHyperlinkClickedCo)
                    {
                        var ci = (OnHyperlinkClickedCo)pattern.EventHandlers.OnHyperlinkClickedEvent;
                        if (!m_questsForNpc.ContainsKey(ci.AcquiredNpc))
                            m_questsForNpc.Add(ci.AcquiredNpc, new HashSet<int>());

                        m_questsForNpc[ci.AcquiredNpc].Add(pattern.Id);
                        if (ci.AcquiredNpc != ci.RewardNpc)
                        {
                            if (!m_questsForNpc.ContainsKey(ci.RewardNpc))
                                m_questsForNpc.Add(ci.RewardNpc, new HashSet<int>());

                            m_questsForNpc[ci.RewardNpc].Add(pattern.Id);
                        }
                    }
                    if (pattern.EventHandlers.OnHyperlinkClickedEvent is OnHyperlinkClickedT)
                    {
                        var t = (OnHyperlinkClickedT)pattern.EventHandlers.OnHyperlinkClickedEvent;
                        if (!m_questsForNpc.ContainsKey(t.AcquiredNpc))
                            m_questsForNpc.Add(t.AcquiredNpc, new HashSet<int>());

                        m_questsForNpc[t.AcquiredNpc].Add(pattern.Id);
                        if(t.TalkNpcs != null)
                        {
                            foreach (var npc in t.TalkNpcs)
                            {
                                if (!m_questsForNpc.ContainsKey(npc.Name))
                                    m_questsForNpc.Add(npc.Name, new HashSet<int>());

                                m_questsForNpc[npc.Name].Add(pattern.Id);
                            }
                        }

                        if (t.AcquiredNpc != t.RewardNpc)
                        {
                            if (!m_questsForNpc.ContainsKey(t.RewardNpc))
                                m_questsForNpc.Add(t.RewardNpc, new HashSet<int>());

                            m_questsForNpc[t.RewardNpc].Add(pattern.Id);
                        }
                    }
                    if (pattern.EventHandlers.OnHyperlinkClickedEvent is OnHyperlinkClickedUI)
                    {
                        var ui = (OnHyperlinkClickedUI)pattern.EventHandlers.OnHyperlinkClickedEvent;

                        if(ui.TalkNpcs != null)
                        {
                            foreach (var npc in ui.TalkNpcs)
                            {
                                if (!m_questsForNpc.ContainsKey(npc.Name))
                                    m_questsForNpc.Add(npc.Name, new HashSet<int>());

                                m_questsForNpc[npc.Name].Add(pattern.Id);
                            }
                        }

                        if (!m_questsForNpc.ContainsKey(ui.RewardNpc))
                            m_questsForNpc.Add(ui.RewardNpc, new HashSet<int>());

                        m_questsForNpc[ui.RewardNpc].Add(pattern.Id);
                    }
                }
                if (pattern.EventHandlers.OnUseItemEvent != null)
                {
                    if (pattern.EventHandlers.OnUseItemEvent is OnUseItemUI)
                    {
                        var ui = (OnUseItemUI)pattern.EventHandlers.OnUseItemEvent;

                        m_questsForUseItem.Add(ui.UseItem, pattern.Id);
                    }
                }
            }
            foreach (var template in DataManager.Instance.QuestTemplates.Values)
            {
                if (template.QuestDropItem1 != null)
                {
                    foreach (var monster in template.QuestDropItem1.Monsters)
                    {
                        if (!m_questsForDrop.ContainsKey(monster)) m_questsForDrop.Add(monster, new HashSet<int>());
                        m_questsForDrop[monster].Add(template.Id);
                    }
                }
                if (template.QuestDropItem2 != null)
                {
                    foreach (var monster in template.QuestDropItem2.Monsters)
                    {
                        if (!m_questsForDrop.ContainsKey(monster)) m_questsForDrop.Add(monster, new HashSet<int>());
                        m_questsForDrop[monster].Add(template.Id);
                    }
                }
                if (template.QuestDropItem3 != null)
                {
                    foreach (var monster in template.QuestDropItem3.Monsters)
                    {
                        if (!m_questsForDrop.ContainsKey(monster)) m_questsForDrop.Add(monster, new HashSet<int>());
                        m_questsForDrop[monster].Add(template.Id);
                    }
                }
                if (template.QuestDropItem4 != null)
                {
                    foreach (var monster in template.QuestDropItem4.Monsters)
                    {
                        if (!m_questsForDrop.ContainsKey(monster)) m_questsForDrop.Add(monster, new HashSet<int>());
                        m_questsForDrop[monster].Add(template.Id);
                    }
                }
            }
            Log.Info($"-> Loaded quests:\t\t{m_onLevelUpEvents.Count + m_onKilledNpcEvents.Count + m_questsForNpc.Count + m_questsForUseItem.Count + m_questsForDrop.Count}");
        }
        bool OnEvent(AOnEvent @event, QuestEnv env)
        {
            if (@event == null) return false;
            return @event.DoPatterns(env);
        }
        public void OnRegisterDrop(PlayerObject player, NpcObject dropedNpc, ref List<DropItem> dropItems, ref HashSet<PlayerObject> looters)
        {
            if (m_questsForDrop.ContainsKey(dropedNpc.Name))
            {
                foreach (var id in m_questsForDrop[dropedNpc.Name])
                {
                    var template = DataManager.Instance.QuestTemplates[id];
                    var players = template.QuestDropItem1.EeachMember.GetPlayers(player).Where(p => (p?.QuestList.Contains(id) ?? false) && (!template.CollectProgress.HasValue || template.CollectProgress.Value == p.QuestList[id].Sections)).ToHashSet();
                    uint[] playerIds = players.Select(p => p.ObjectId).ToArray();
                    if (template.QuestDropItem1 != null && Utility.Probability(template.QuestDropItem1.Prob))
                    {
                        dropItems.Add(new DropItem((byte)dropItems.Count, DataManager.Instance.ItemTemplates[template.QuestDropItem1.Name].Id, 1, true, playerIds));
                    }
                    if (template.QuestDropItem2 != null && Utility.Probability(template.QuestDropItem2.Prob))
                    {
                        dropItems.Add(new DropItem((byte)dropItems.Count, DataManager.Instance.ItemTemplates[template.QuestDropItem2.Name].Id, 1, true, playerIds));
                    }
                    if (template.QuestDropItem3 != null && Utility.Probability(template.QuestDropItem3.Prob))
                    {
                        dropItems.Add(new DropItem((byte)dropItems.Count, DataManager.Instance.ItemTemplates[template.QuestDropItem3.Name].Id, 1, true, playerIds));
                    }
                    if (template.QuestDropItem4 != null && Utility.Probability(template.QuestDropItem4.Prob))
                    {
                        dropItems.Add(new DropItem((byte)dropItems.Count, DataManager.Instance.ItemTemplates[template.QuestDropItem4.Name].Id, 1, true, playerIds));
                    }
                    looters = looters.Concat(players).ToHashSet();
                }
            }
        }
        public bool OnHyperlinkClicked(PlayerObject player, HyperLink hyperLink, int questId)
        {
            if (!DataManager.Instance.QuestAiPatterns.Contains(questId)) return false;
            var questAiPattern = DataManager.Instance.QuestAiPatterns[questId];
            return OnEvent(questAiPattern.EventHandlers.OnHyperlinkClickedEvent, QuestEnv.OnHyperlinkClicked(player, hyperLink, questId));
        }
        public void OnLevelUp(PlayerObject player)
        {
            foreach (var @event in m_onLevelUpEvents)
            {
                OnEvent(@event, QuestEnv.OnLevelUp(player));
            }
        }
        public void OnKilledNpc(PlayerObject player, NpcObject killedNpc)
        {
            if (m_onKilledNpcEvents.ContainsKey(killedNpc.Name))
            {
                foreach (var @event in m_onKilledNpcEvents[killedNpc.Name])
                {
                    if(player.QuestList.Contains(@event.QuestAiPattern.Id))
                    {
                        OnEvent(@event, QuestEnv.OnKilledNpc(player, killedNpc, @event.QuestAiPattern.Id));
                    }
                }
            }
        }
        public bool OnUseItem(PlayerObject player, ItemObject useItem)
        {
            if (m_questsForUseItem.ContainsKey(useItem.Template.Name))
            {
                int questId = m_questsForUseItem[useItem.Template.Name];
                if (questId == 0 || !DataManager.Instance.QuestAiPatterns.Contains(questId)) return false;
                var questAiPattern = DataManager.Instance.QuestAiPatterns[questId];
                return OnEvent(questAiPattern.EventHandlers.OnUseItemEvent, QuestEnv.OnUseItem(player, useItem, questId));
            }
            return false;
        }
        public HashSet<int> GetQuestForNpc(string npcName)
        {
            if (m_questsForNpc.ContainsKey(npcName))
                return m_questsForNpc[npcName];
            return new HashSet<int>();
        }
    }
}
