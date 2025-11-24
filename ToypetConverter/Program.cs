using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace ToypetConverter
{
    public class Program
    {
        public class Familiar
        {
            [XmlElement("id")]
            public int id;
            [XmlAnyElement]
            public List<XmlElement> elements;
        }
        [XmlRoot("familiars")]
        public class Familiars
        {
            [XmlElement("familiar")]
            public List<Familiar> FamiliarTemplates;
        }
        [XmlRoot("client_familiars")]
        public class ClientFamiliars
        {
            [XmlElement("client_familiar")]
            public List<Familiar> FamiliarTemplates;
        }
        protected static DirectoryInfo m_directory = new DirectoryInfo(@"C:\Users\Hikaru\source\repos\aion-mc\GameWorldServer\Data\Templates\Npcs\Ai\");
        static void Main(string[] args)
        {
            HashSet<string> set = new HashSet<string>();
            HashSet<string> set2 = new HashSet<string>();
            foreach (var file in m_directory.GetFiles("NpcAIPatterns*.xml", SearchOption.AllDirectories))
            {
                var ser = new XmlSerializer(typeof(npcAis));
                var ais = (npcAis)ser.Deserialize(File.OpenRead(file.FullName));
                foreach (var ai in ais.npcAisa)
                {
                    if (ai.event_handlers != null)
                    {
                        foreach (var name in ai.event_handlers)
                        {
                            foreach (var prop in name.GetType().GetProperties())
                            {
                                if (null != prop.GetValue(name))
                                {
                                    foreach (var pattern in ((XmlEventP)prop.GetValue(name)).patterns)
                                    {
                                        if (pattern.actions != null)
                                            foreach (var item in pattern.actions.values)
                                            {
                                                set.Add(item.Name);
                                            }
                                        if (pattern.conditions != null)
                                            foreach (var item in pattern.conditions.values)
                                            {
                                                set2.Add(item.Name);
                                            }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine("actions");
            foreach (var name in set)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("condtions");
            foreach (var name in set2)
            {
                Console.WriteLine(name);
            }
            Console.ReadLine();
            //var ser = new XmlSerializer(typeof(ClientFamiliars));
            //var clientTemplates = (ClientFamiliars)ser.Deserialize(File.OpenRead(@"E:\Aion\Client\Data\func_pet\familiars.xml"));
            //ser = new XmlSerializer(typeof(Familiars));
            //var templates = (Familiars)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Downloads\AION_LIVE_SERVER\Map\XML\familiars.xml"));

            //foreach (var temp1 in clientTemplates.FamiliarTemplates)
            //{
            //    var temp2 = templates.FamiliarTemplates.Find(f => f.id == temp1.id);
            //    List<XmlElement> removing = new List<XmlElement>();
            //    foreach (var item in temp2.elements)
            //    {
            //        var element = temp1.elements.FirstOrDefault(t => t.Name == item.Name);
            //        if (element != null)
            //        {
            //            if (!element.InnerText.Equals(item.InnerText, StringComparison.OrdinalIgnoreCase))
            //                item.InnerText = element.InnerText;
            //        }
            //        else
            //        {
            //            if (item.Name.Contains("bonus_attr"))
            //                removing.Add(item);
            //        }
            //    }
            //    temp2.elements.RemoveAll(e => removing.Contains(e));
            //}

            //ser.Serialize(File.OpenWrite(@"C:\Users\Hikaru\source\repos\aion-mc\GameWorldServer\Data\Templates\Familiars\familiars_2.xml"), templates);
        }
        [XmlRoot("npc_ai_patterns")]
        public class npcAis
        {
            [XmlElement("npc_ai_pattern")]
            public List<npcAi> npcAisa;
        }
        public class npcAi
        {
            [XmlElement("name")]
            public string name;
            [XmlElement("event_handlers")]
            public List<XmlEventH> event_handlers;
            [XmlElement("action_category")]
            public string ActionCategory { get; set; }
            [XmlElement("priority")]
            public int Priority { get; set; }
        }
    }
    public class XmlEventH
    {
        [XmlElement("on_see_user")]
        public XmlEventP OnSeeUserEvent { get; set; }
        [XmlElement("on_enter_attack_state")]
        public XmlEventP OnEnterAttackStateEvent { get; set; }
        [XmlElement("on_battle_timer")]
        public XmlEventP OnBattleTimerEvent { get; set; }
        [XmlElement("on_wake_up")]
        public XmlEventP OnWakeUpEvent { get; set; }
        [XmlElement("on_arrived_at_waypoint")]
        public XmlEventP OnArrivedAtWaypointEvent { get; set; }
        [XmlElement("on_die")]
        public XmlEventP OnDieEvent { get; set; }
        [XmlElement("on_message")]
        public XmlEventP OnMessageEvent { get; set; }
        [XmlElement("on_attacked")]
        public XmlEventP OnAttackedEvent { get; set; }
        [XmlElement("on_spelled")]
        public XmlEventP OnSpelledEvent { get; set; }
        [XmlElement("on_see_friend_attacked")]
        public XmlEventP OnSeeFriendAttackedEvent { get; set; }
        [XmlElement("on_friend_spelled")]
        public XmlEventP OnFriendSpelledEvent { get; set; }
        [XmlElement("on_leave_attack_state")]
        public XmlEventP OnLeaveAttackStateEvent { get; set; }
        [XmlElement("on_killed_by_user")]
        public XmlEventP OnKilledByUserEvent { get; set; }
        [XmlElement("on_enter_abnormal_state")]
        public XmlEventP OnEnterAbnormalStateEvent { get; set; }
        [XmlElement("on_sense_friend_killed_by_user")]
        public XmlEventP OnSenseFriendKilledByUserEvent { get; set; }
        [XmlElement("on_killed_by_npc")]
        public XmlEventP OnKilledByNpcEvent { get; set; }
        [XmlElement("on_stop_to_flee")]
        public XmlEventP OnStopToFleeEvent { get; set; }
        [XmlElement("on_see_user_move")]
        public XmlEventP OnSeeUserMoveEvent { get; set; }
        [XmlElement("on_idle_timer")]
        public XmlEventP OnIdleTimerEvent { get; set; }
        [XmlElement("on_enter_idle_state")]
        public XmlEventP OnEnterIdleStateEvent { get; set; }
        [XmlElement("on_despawn")]
        public XmlEventP OnDespawnEvent { get; set; }
        [XmlElement("on_see_npc")]
        public XmlEventP OnSeeNpcEvent { get; set; }
        [XmlElement("on_see_friend_attacking")]
        public XmlEventP OnSeeFriendAttackingEvent { get; set; }
        [XmlElement("on_friend_spelling")]
        public XmlEventP OnFriendSpellingEvent { get; set; }
        [XmlElement("on_stop_to_random_move")]
        public XmlEventP OnStopToRandomMoveEvent { get; set; }
        [XmlElement("on_talked_by_user")]
        public XmlEventP OnTalkedByUserEvent { get; set; }
        [XmlElement("on_most_hating_updated")]
        public XmlEventP OnMostHatingUpdatedEvent { get; set; }
        [XmlElement("on_see_npc_move")]
        public XmlEventP OnSeeNpcMoveEvent { get; set; }
        [XmlElement("on_see_friend_killed_by_user")]
        public XmlEventP OnSeeFriendKilledByUserEvent { get; set; }
        [XmlElement("on_see_spell")]
        public XmlEventP OnSeeSpellEvent { get; set; }
        [XmlElement("on_leave_abnormal_state")]
        public XmlEventP OnLeaveAbnormalStateEvent { get; set; }
        [XmlElement("on_damaged")]
        public XmlEventP OnDamagedEvent { get; set; }
        [XmlElement("on_friend_enter_attack_state")]
        public XmlEventP OnFriendEnterAttackStateEvent { get; set; }
        [XmlElement("on_casted")]
        public XmlEventP OnCastedEvent { get; set; }
        [XmlElement("on_arrived_at_point")]
        public XmlEventP OnArrivedAtPointEvent { get; set; }
        [XmlElement("on_enter_return_sp")]
        public XmlEventP OnEnterReturnSpEvent { get; set; }
        [XmlElement("on_leave_return_sp")]
        public XmlEventP OnLeaveReturnSpEvent { get; set; }
        [XmlElement("on_hyperlink_clicked")]
        public XmlEventP OnHyperlinkClickedEvent { get; set; }
        [XmlElement("on_quest_finished")]
        public XmlEventP OnQuestFinishedEvent { get; set; }
        [XmlElement("on_user_leave_sensory_area")]
        public XmlEventP OnUserLeaveSensoryAreaEvent { get; set; }
        [XmlElement("on_user_enter_sensory_area")]
        public XmlEventP OnUserEnterSensoryAreaEvent { get; set; }
        [XmlElement("on_see_attacked")]
        public XmlEventP OnSeeAttackedEvent { get; set; }
        [XmlElement("on_see_master_spelled")]
        public XmlEventP OnSeeMasterSpelledEvent { get; set; }
        [XmlElement("on_healed_by_user")]
        public XmlEventP OnHealedByUserEvent { get; set; }
        [XmlElement("on_leave_wakeup_state")]
        public XmlEventP OnLeaveWakeupStateEvent { get; set; }
        [XmlElement("on_enter_wakeup_state")]
        public XmlEventP OnEnterWakeupStateEvent { get; set; }
        [XmlElement("on_party_mbr_attacking")]
        public XmlEventP OnPartyMbrAttackingEvent { get; set; }
        [XmlElement("on_party_mbr_attacked")]
        public XmlEventP OnPartyMbrAttackedEvent { get; set; }
        [XmlElement("on_party_mbr_spelled")]
        public XmlEventP OnPartyMbrSpelledEvent { get; set; }
        [XmlElement("on_party_mbr_enter_attack_state")]
        public XmlEventP OnPartyMbrEnterAttackStateEvent { get; set; }
        [XmlElement("on_gauge_begin")]
        public XmlEventP OnGaugeBeginEvent { get; set; }
        [XmlElement("on_gauge_stop")]
        public XmlEventP OnGaugeStopEvent { get; set; }
        [XmlElement("on_gauge_end")]
        public XmlEventP OnGaugeEndEvent { get; set; }
        [XmlElement("on_master_attacked")]
        public XmlEventP OnMasterAttackedEvent { get; set; }
        [XmlElement("on_goto_sp")]
        public XmlEventP OnGotoSpEvent { get; set; }
        [XmlElement("on_end_feared")]
        public XmlEventP OnEndFearedEvent { get; set; }
        [XmlElement("on_quit_cutscene")]
        public XmlEventP OnQuitCutsceneEvent { get; set; }
    }
    public class XmlEventP
    {
        [XmlElement("pattern")]
        public List<XmlPattern> patterns;
        public class XmlPattern
        {
            [XmlElement("conditions")]
            public XmlPatternValue conditions;
            [XmlElement("actions")]
            public XmlPatternValue actions;
            public class XmlPatternValue
            {
                [XmlAnyElement]
                public XmlElement[] values;
            }
        }
    }
}
