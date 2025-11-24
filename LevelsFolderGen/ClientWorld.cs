using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace LevelsFolderGen
{
    [XmlRoot("world_id")]
    public class ClientWorld 
    {
        [XmlElement("data")]
        public List<WorldIdData> WorldDataTemplates;
        public int GetSize()
        {
            return WorldDataTemplates.Count;
        }

        public void PostDeserialize()
        {
            foreach (WorldIdData worldData in WorldDataTemplates)
            {
                worldData.PostDeserialize();
            }
        }
    }
    public class WorldIdData 
    {
        string[] RejectedElements = new string[] { };

        [XmlAttribute("id")]
        public int Id;
        //[XmlAttribute("allow_event_chat")]
        //public bool AllowEventChat;
        //[XmlAttribute("except_intersvr")]
        //public byte ExceptIntersvr;
        //[XmlAttribute("except_specialize")]
        //public byte ExceptSpecialize;
        //[XmlAttribute("hidden_twin_count")]
        //public short HiddenTwinCount;
        //[XmlAttribute("beginner_hidden_twin_count")]
        //public short BeginnerHiddenTwinCount;
        //[XmlAttribute("beginner_twin_count")]
        //public short BeginnerTwinCount;
        //[XmlAttribute("twin_count")]
        //public short TwinCount;
        //[XmlAttribute("cool_time")]
        //public short CoolTime;
        //[XmlAttribute("unsummon_at_enter")]
        //public bool UnSummonAtEnter;
        //[XmlAttribute("item_prohibit_set_id")]
        //public short ItemProhibitSetId;
        //[XmlAttribute("looting_level")]
        //public byte LootingLevel;
        //[XmlAttribute("looting_auth")]
        //public string LootingAuth;
        //[XmlAttribute("reward_range")]
        //public short RewardRange;
        //[XmlAttribute("no_return_battlefield")]
        //public bool NoReturnBattlefield;
        //[XmlAttribute("pve_attack_ratio_magical_dark")]
        //public short PveAttackRatioMagicalDark;
        //[XmlAttribute("pve_attack_ratio_magical_light")]
        //public short PveAttackRatioMagicalLight;
        //[XmlAttribute("pve_attack_ratio_physical_dark")]
        //public short PveAttackRatioPhysicalDark;
        //[XmlAttribute("pve_attack_ratio_physical_light")]
        //public short PveAttackRatioPhysicalLight;
        //[XmlAttribute("pve_defend_ratio_magical_dark")]
        //public short PveDefendRatioMagicalDark;
        //[XmlAttribute("pve_defend_ratio_magical_light")]
        //public short PveDefendRatioMagicalLight;
        //[XmlAttribute("pve_defend_ratio_physical_dark")]
        //public short PveDefendRatioPhysicalDark;
        //[XmlAttribute("pve_defend_ratio_physical_light")]
        //public short PveDefendRatioPhysicalLight;
        //[XmlAttribute("sp_pve_attack_ratio_magical_dark")]
        //public short SpPveAttackRatioMagicalDark;
        //[XmlAttribute("sp_pve_attack_ratio_magical_light")]
        //public short SpPveAttackRatioMagicalLight;
        //[XmlAttribute("sp_pve_attack_ratio_physical_dark")]
        //public short SpPveAttackRatioPhysicalDark;
        //[XmlAttribute("sp_pve_attack_ratio_physical_light")]
        //public short SpPveAttackRatioPhysicalLight;
        //[XmlAttribute("sp_pve_defend_ratio_magical_dark")]
        //public short SpPveDefendRatioMagicalDark;
        //[XmlAttribute("sp_pve_defend_ratio_magical_light")]
        //public short SpPveDefendRatioMagicalLight;
        //[XmlAttribute("sp_pve_defend_ratio_physical_dark")]
        //public short SpPveDefendRatioPhysicalDark;
        //[XmlAttribute("sp_pve_defend_ratio_physical_light")]
        //public short SpPveDefendRatioPhysicalLight;
        //[XmlAttribute("spvp_time_name")]
        //public string SpvpTimeName;
        //[XmlAttribute("show_pvp_option_area")]
        //public bool ShowPvpOptionArea;
        //[XmlAttribute("show_pvp_state")]
        //public bool ShowPvpState;
        //[XmlAttribute("pvp_option")]
        //public byte PvpOption;
        //[XmlAttribute("duel_option")]
        //public byte DuelOption;
        //[XmlAttribute("is_countpk")]
        //public bool IsCountPk;
        //[XmlAttribute("prison")]
        //public bool Prison;
        //[XmlAttribute("skill_prohibit_set_id")]
        //public short SkillProhibiSetId;
        //[XmlAttribute("max_user")]
        //public short MaxUser;
        //[XmlAttribute("max_move_broadcast_count")]
        //public short MaxMoveBroadcastCount;
        //[XmlAttribute("min_move_broadcast_range")]
        //public short MinMoveBroadcastRange;
        //[XmlAttribute("nomove_twinMaxUser")]
        //public bool NoMoveTwinMaxUser;
        //[XmlAttribute("enable_chase_user_by_trace")]
        //public bool EnableChaseUserByTrace;
        //[XmlAttribute("except_buff")]
        //public bool ExceptBuff;
        //[XmlAttribute("min_attack_dist_chase_user_by_trace")]
        //public float MinAttackDistChaseUserByTrace;
        //[XmlAttribute("Op_Risen_coord_light")]
        //public string OpRisenCoordLight;
        //[XmlAttribute("Op_Risen_coord_dark")]
        //public string OpRisenCoordDark;
        [XmlText]
        public string Name;
        [XmlIgnore]
        public bool IsInstance { get; private set; }
        [XmlIgnore]
        public ZoneMap ZoneMap { get; set; } = null;

        public void PostDeserialize()
        {
            Name = Name.ToLower();
            IsInstance = Name.StartsWith("id");//id =? instance dungeon
        }
    }
}
