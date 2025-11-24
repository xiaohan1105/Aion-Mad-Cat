using QuestConverter.Models;
using QuestConverter.Patterns;
using QuestConverter.Patterns.CollectItems;
using QuestConverter.Patterns.CollectItems.Events;
using QuestConverter.Patterns.Combine;
using QuestConverter.Patterns.Handlers;
using QuestConverter.Patterns.Hunt;
using QuestConverter.Patterns.Hunt.Events;
using QuestConverter.Patterns.Talk;
using QuestConverter.Patterns.Talk.Events;
using QuestConverter.Patterns.UseItem;
using QuestConverter.Patterns.UseItem.Events;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter
{
    public class Program
    {
        public static string Normalize(string str)
        {
            if (str == null)
                return null;
            return str.ToLower().Trim().Replace("\0", "");
        }
        static void Main(string[] args)
        {
            Dictionary<int, IQuest> quests = new Dictionary<int, IQuest>();
            XmlSerializer ser;
            //ser = new XmlSerializer(typeof(CollectItemQuests));
            //CollectItemQuests collectItemQuest = (CollectItemQuests)ser.Deserialize(new StreamReader(@"./Quest_SimpleCollectItem.xml"));
            //foreach (var item in collectItemQuest.SimpleCollectItems)
            //{
            //    quests.Add(item.Id, item);
            //}
            //ser = new XmlSerializer(typeof(HuntQuests));
            //HuntQuests huntQuest = (HuntQuests)ser.Deserialize(new StreamReader(@"./Quest_SimpleHunt.xml"));
            //foreach (var item in huntQuest.SimpleHunts)
            //{
            //    quests.Add(item.Id, item);
            //}
            //ser = new XmlSerializer(typeof(TalkQuests));
            //TalkQuests talkQuests = (TalkQuests)ser.Deserialize(new StreamReader(@"./Quest_SimpleTalk.xml"));
            //foreach (var item in talkQuests.SimpleTalks)
            //{
            //    quests.Add(item.Id, item);
            //}

            //ser = new XmlSerializer(typeof(UseItemQuests));
            //UseItemQuests useItemQuests = (UseItemQuests)ser.Deserialize(new StreamReader(@"./Quest_SimpleUseItem.xml"));
            //foreach (var item in useItemQuests.SimpleUseItems)
            //{
            //    quests.Add(item.Id, item);
            //}


            ser = new XmlSerializer(typeof(ClientCombineTasks));
            ClientCombineTasks combQuests = (ClientCombineTasks)ser.Deserialize(new StreamReader(@"./Quest_CombineTask.xml"));
            foreach (var item in combQuests.CombinationQuests)
            {
                quests.Add(item.Id, item);
            }

            //ser = new XmlSerializer(typeof(ClientQuestWorlds));
            //ClientQuestWorlds clientQuestWorlds = (ClientQuestWorlds)ser.Deserialize(new StreamReader(@"./client_quest_world.xml"));
            //clientQuestWorlds.PostDeserialize();
            ser = new XmlSerializer(typeof(ClientQuests));
            ClientQuests clientQuests = (ClientQuests)ser.Deserialize(new StreamReader(@"./quest.xml"));
            clientQuests.PostDeserialize();
            QuestAiPatterns combPattens = new QuestAiPatterns();
            combPattens.Patterns = new List<Patterns.QuestAiPattern>();
            foreach (var questPatt in combQuests.CombinationQuests)
            {
                var items = new StringBuilder().Append(questPatt.give_component1).Append(":").Append(questPatt.give_component2).ToString().Split(':').Where(c => c != "").ToArray();
                combPattens.Patterns.Add(new CombinePattern()
                {
                    Id = questPatt.Id,
                    Name = clientQuests.Templates.Find(q => q.Id == questPatt.Id).Name,
                    CoEventHandlers = new CombineEventHandlers()
                    {
                        OnHyperlinkClickedCiEvent = new Patterns.Combine.Events.OnHyperlinkClickedCo()
                        {
                            AcquiredNpc = questPatt.StartNpc,
                            Combineskill = questPatt.combineskill,
                            CombineSkillpoint = questPatt.combine_skillpoint,
                            ProductItem = questPatt.product,
                            RecipeName = questPatt.recipe_name,
                            RewardNpc = questPatt.EndNpc,
                            GiveItems = items
                        }
                    }
                });
            }
            ser = new XmlSerializer(typeof(QuestAiPatterns));
            using (var writer = new StreamWriter(@"./out/QuestPatterns_combines.xml", false))
            {
                ser.Serialize(writer, combPattens);
            }

            //ser = new XmlSerializer(typeof(WorldsData));
            //WorldsData worldsData = (WorldsData)ser.Deserialize(new StreamReader(@"./worlds_template.xml"));

            //Dictionary<string, QuestAiPatterns> questsByWorld = new Dictionary<string, QuestAiPatterns>();

            //foreach (var worldQuest in clientQuestWorlds.Templates)
            //{
            //    if (worldQuest.World1 != null)
            //    {
            //        ser = new XmlSerializer(typeof(QuestAiPatterns), "");
            //        if (!questsByWorld.ContainsKey(worldQuest.World1))
            //            questsByWorld.Add(worldQuest.World1, new QuestAiPatterns());
            //        QuestAiPatterns questAiPatterns = questsByWorld[worldQuest.World1];
            //        var worldQuests = clientQuests.Templates.Where(q => q.Category2 == worldQuest.Name).ToList();
            //        foreach (var quest in worldQuests)
            //        {
            //            if (quests.ContainsKey(quest.Id))
            //            {
            //                var questPatt = quests[quest.Id];
            //                if (questPatt is SimpleCollectItem)
            //                {
            //                    var collect = (SimpleCollectItem)questPatt;
            //                    if (questAiPatterns.Patterns == null)
            //                        questAiPatterns.Patterns = new List<QuestAiPattern>();

            //                    questAiPatterns.Patterns.Add(new CollectItemsPattern
            //                    {
            //                        Id = quest.Id,
            //                        Name = quest.Name,
            //                        CiEventHandlers = new CollectItemsEventHandler()
            //                        {
            //                            OnHyperlinkClickedCiEvent = new OnHyperlinkClickedCi
            //                            {
            //                                AcquiredNpc = collect.acquired_npc_name,
            //                                m_giveItem = collect.give_item?.Remove(0, 5) ?? null,
            //                                RewardNpc = collect.reward_npc_name
            //                            }
            //                        }
            //                    });
            //                }
            //                if (questPatt is SimpleHunt)
            //                {
            //                    var hunt = (SimpleHunt)questPatt;
            //                    if (questAiPatterns.Patterns == null)
            //                        questAiPatterns.Patterns = new List<QuestAiPattern>();

            //                    HuntPattern huntPattern = null;
            //                    questAiPatterns.Patterns.Add(huntPattern = new HuntPattern
            //                    {
            //                        Id = quest.Id,
            //                        Name = quest.Name,
            //                        HEventHandlers = new HuntEventHandler
            //                        {
            //                            OnHyperlinkClickedHEvent = new OnHyperlinkClickedH
            //                            {
            //                                AcquiredNpc = hunt.acquired_npc_name,
            //                                give_item = hunt.give_item?.Remove(0, 5) ?? null,
            //                                RewardNpc = hunt.reward_npc_name
            //                            },
            //                            OnKilledNpcHEvent = new OnKilledNpcH
            //                            {
            //                                KillNpcsGroups = new List<KillNpcsGroup>()
            //                            }
            //                        }
            //                    });
            //                    if (hunt.monster1 != null)
            //                    {
            //                        huntPattern.HEventHandlers.OnKilledNpcHEvent.KillNpcsGroups.Add(new KillNpcsGroup
            //                        {
            //                            KillNpcs = Normalize(hunt.monster1).Replace(" ", "").Split(","),
            //                            Number = hunt.count1,
            //                            Section = 0
            //                        });
            //                    }
            //                    if (hunt.monster2 != null)
            //                    {
            //                        huntPattern.HEventHandlers.OnKilledNpcHEvent.KillNpcsGroups.Add(new KillNpcsGroup
            //                        {
            //                            KillNpcs = Normalize(hunt.monster2).Replace(" ", "").Split(","),
            //                            Number = hunt.count2,
            //                            Section = 1
            //                        });
            //                    }
            //                    if (hunt.monster3 != null)
            //                    {
            //                        huntPattern.HEventHandlers.OnKilledNpcHEvent.KillNpcsGroups.Add(new KillNpcsGroup
            //                        {
            //                            KillNpcs = Normalize(hunt.monster3).Replace(" ", "").Split(","),
            //                            Number = hunt.count3,
            //                            Section = 2
            //                        });
            //                    }
            //                    if (hunt.monster4 != null)
            //                    {
            //                        huntPattern.HEventHandlers.OnKilledNpcHEvent.KillNpcsGroups.Add(new KillNpcsGroup
            //                        {
            //                            KillNpcs = Normalize(hunt.monster4).Replace(" ", "").Split(","),
            //                            Number = hunt.count4,
            //                            Section = 3
            //                        });
            //                    }
            //                    if (hunt.monster5 != null)
            //                    {
            //                        huntPattern.HEventHandlers.OnKilledNpcHEvent.KillNpcsGroups.Add(new KillNpcsGroup
            //                        {
            //                            KillNpcs = Normalize(hunt.monster5).Replace(" ", "").Split(","),
            //                            Number = hunt.count5,
            //                            Section = 4
            //                        });
            //                    }
            //                }
            //                if (questPatt is SimpleTalk)
            //                {
            //                    var talk = (SimpleTalk)questPatt;
            //                    if (questAiPatterns.Patterns == null)
            //                        questAiPatterns.Patterns = new List<QuestAiPattern>();

            //                    TalkPattern talkPattern = null;
            //                    questAiPatterns.Patterns.Add(talkPattern = new TalkPattern
            //                    {
            //                        Id = quest.Id,
            //                        Name = quest.Name,
            //                        TEventHandlers = new TalkEventHandler
            //                        {
            //                            OnHyperlinkClickedTEvent = new OnHyperlinkClickedT
            //                            {
            //                                AcquiredNpc = talk.acquired_npc_name,
            //                                ItemCheck = talk.item_check,
            //                                RewardNpc = talk.reward_npc_name
            //                            }
            //                        }
            //                    });
            //                    if (talk.give_item != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 0,
            //                            m_item = talk.give_item.Remove(0, 5),
            //                        });
            //                    }
            //                    if (talk.give_item1 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 1,
            //                            m_item = talk.give_item1.Remove(0, 5),
            //                        });
            //                    }
            //                    if (talk.give_item2 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 2,
            //                            m_item = talk.give_item2.Remove(0, 5),
            //                        });
            //                    }
            //                    if (talk.give_item3 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.GiveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 3,
            //                            m_item = talk.give_item3.Remove(0, 5),
            //                        });
            //                    }
            //                    if (talk.remove_item1 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 1,
            //                            m_item = talk.remove_item1.Remove(0, 5),
            //                        });
            //                    }
            //                    if (talk.remove_item2 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 2,
            //                            m_item = talk.remove_item2.Remove(0, 5),
            //                        });
            //                    }
            //                    if (talk.remove_item3 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.RemoveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 3,
            //                            m_item = talk.remove_item3.Remove(0, 5),
            //                        });
            //                    }
            //                    if (talk.talk_npc1 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs = new List<OnHyperlinkClickedT.TalkNpcTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs.Add(new OnHyperlinkClickedT.TalkNpcTag
            //                        {
            //                            SectionVal = 1,
            //                            Name = talk.talk_npc1,
            //                        });
            //                    }
            //                    if (talk.talk_npc2 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs = new List<OnHyperlinkClickedT.TalkNpcTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs.Add(new OnHyperlinkClickedT.TalkNpcTag
            //                        {
            //                            SectionVal = 2,
            //                            Name = talk.talk_npc2,
            //                        });
            //                    }
            //                    if (talk.talk_npc3 != null)
            //                    {
            //                        if (talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs == null)
            //                            talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs = new List<OnHyperlinkClickedT.TalkNpcTag>();
            //                        talkPattern.TEventHandlers.OnHyperlinkClickedTEvent.TalkNpcs.Add(new OnHyperlinkClickedT.TalkNpcTag
            //                        {
            //                            SectionVal = 3,
            //                            Name = talk.talk_npc3,
            //                        });
            //                    }
            //                }
            //                if (questPatt is SimpleUseItem)
            //                {
            //                    var useItem = (SimpleUseItem)questPatt;
            //                    if (questAiPatterns.Patterns == null)
            //                        questAiPatterns.Patterns = new List<QuestAiPattern>();

            //                    UseItemPattern useItemPattern = null;
            //                    questAiPatterns.Patterns.Add(useItemPattern = new UseItemPattern
            //                    {
            //                        Id = quest.Id,
            //                        Name = quest.Name,
            //                        UIEventHandlers = new UseItemEventHandler
            //                        {
            //                            OnHyperlinkClickedUIEvent = new OnHyperlinkClickedUI
            //                            {
            //                                ItemCheck = useItem.item_check,
            //                                RewardNpc = useItem.reward_npc_name
            //                            },
            //                            OnUseItemUIEvent = new OnUseItemUI
            //                            {
            //                                UseItem = useItem.use_item_name.Remove(0, 5)
            //                            }
            //                        }
            //                    });
            //                    if (useItem.give_item != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 0,
            //                            m_item = useItem.give_item.Remove(0, 5),
            //                        });
            //                    }
            //                    if (useItem.give_item1 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 1,
            //                            m_item = useItem.give_item1.Remove(0, 5),
            //                        });
            //                    }
            //                    if (useItem.give_item2 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 2,
            //                            m_item = useItem.give_item2.Remove(0, 5),
            //                        });
            //                    }
            //                    if (useItem.give_item3 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.GiveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 3,
            //                            m_item = useItem.give_item3.Remove(0, 5),
            //                        });
            //                    }
            //                    if (useItem.remove_item1 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 1,
            //                            m_item = useItem.remove_item1.Remove(0, 5),
            //                        });
            //                    }
            //                    if (useItem.remove_item2 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 2,
            //                            m_item = useItem.remove_item2.Remove(0, 5),
            //                        });
            //                    }
            //                    if (useItem.remove_item3 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems = new List<OnHyperlinkClickedT.ItemTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.RemoveItems.Add(new OnHyperlinkClickedT.ItemTag
            //                        {
            //                            SectionVal = 3,
            //                            m_item = useItem.remove_item3.Remove(0, 5),
            //                        });
            //                    }
            //                    if (useItem.talk_npc1 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs = new List<OnHyperlinkClickedT.TalkNpcTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs.Add(new OnHyperlinkClickedT.TalkNpcTag
            //                        {
            //                            SectionVal = 1,
            //                            Name = useItem.talk_npc1,
            //                        });
            //                    }
            //                    if (useItem.talk_npc2 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs = new List<OnHyperlinkClickedT.TalkNpcTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs.Add(new OnHyperlinkClickedT.TalkNpcTag
            //                        {
            //                            SectionVal = 2,
            //                            Name = useItem.talk_npc2,
            //                        });
            //                    }
            //                    if (useItem.talk_npc3 != null)
            //                    {
            //                        if (useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs == null)
            //                            useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs = new List<OnHyperlinkClickedT.TalkNpcTag>();
            //                        useItemPattern.UIEventHandlers.OnHyperlinkClickedUIEvent.TalkNpcs.Add(new OnHyperlinkClickedT.TalkNpcTag
            //                        {
            //                            SectionVal = 3,
            //                            Name = useItem.talk_npc3,
            //                        });
            //                    }

            //                }
            //            }
            //        }
            //    }
            //}
            //foreach (var item in questsByWorld)
            //{
            //    using (var writer = new StreamWriter(@"./out/QuestPatterns_" + item.Key + ".xml"))
            //    {
            //        ser.Serialize(writer, item.Value);
            //    }
            //}
        }
    }
}
