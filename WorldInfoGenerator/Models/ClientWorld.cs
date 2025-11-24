using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace WorldInfoGenerator.Models
{
    [XmlRoot("world_id")]
    public class ClientWorld
    {
        [XmlElement("data")]
        public List<WorldMapData> WorldDataTemplates;
    }
    public class WorldMapData 
    {

        [XmlAttribute("id")]
        public int Id;
        [XmlIgnore]
        public bool AllowEventChat { get; set; } = false;

        [XmlAttribute("allow_event_chat")]
        public string AllowEventChatSerialize
        {
            get { return this.AllowEventChat ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.AllowEventChat = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.AllowEventChat = false;
                else
                    this.AllowEventChat = XmlConvert.ToBoolean(value);
            }
        }
        [XmlAttribute("except_intersvr")]
        public byte ExceptIntersvr;
        [XmlAttribute("except_specialize")]
        public byte ExceptSpecialize;
        [XmlAttribute("hidden_twin_count")]
        public short HiddenTwinCount;
        [XmlAttribute("beginner_hidden_twin_count")]
        public short BeginnerHiddenTwinCount;
        [XmlAttribute("beginner_twin_count")]
        public short BeginnerTwinCount;
        [XmlAttribute("twin_count")]
        public short TwinCount;
        [XmlAttribute("cool_time")]
        public short CoolTime;
        [XmlIgnore]
        public bool UnSummonAtEnter { get; set; } = false;

        [XmlAttribute("unsummon_at_enter")]
        public string UnSummonAtEnterSerialize
        {
            get { return this.UnSummonAtEnter ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.UnSummonAtEnter = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.UnSummonAtEnter = false;
                else
                    this.UnSummonAtEnter = XmlConvert.ToBoolean(value);
            }
        }
        [XmlAttribute("item_prohibit_set_id")]
        public short ItemProhibitSetId;
        [XmlAttribute("looting_level")]
        public byte LootingLevel;
        [XmlAttribute("looting_auth")]
        public string LootingAuth;
        [XmlAttribute("reward_range")]
        public short RewardRange;
        [XmlIgnore]
        public bool NoReturnBattlefield { get; set; } = false;

        [XmlAttribute("no_return_battlefield")]
        public string NoReturnBattlefieldSerialize
        {
            get { return this.NoReturnBattlefield ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.NoReturnBattlefield = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.NoReturnBattlefield = false;
                else
                    this.NoReturnBattlefield = XmlConvert.ToBoolean(value);
            }
        }
        [XmlAttribute("pve_attack_ratio_magical_dark")]
        public short PveAttackRatioMagicalDark;
        [XmlAttribute("pve_attack_ratio_magical_light")]
        public short PveAttackRatioMagicalLight;
        [XmlAttribute("pve_attack_ratio_physical_dark")]
        public short PveAttackRatioPhysicalDark;
        [XmlAttribute("pve_attack_ratio_physical_light")]
        public short PveAttackRatioPhysicalLight;
        [XmlAttribute("pve_defend_ratio_magical_dark")]
        public short PveDefendRatioMagicalDark;
        [XmlAttribute("pve_defend_ratio_magical_light")]
        public short PveDefendRatioMagicalLight;
        [XmlAttribute("pve_defend_ratio_physical_dark")]
        public short PveDefendRatioPhysicalDark;
        [XmlAttribute("pve_defend_ratio_physical_light")]
        public short PveDefendRatioPhysicalLight;
        [XmlAttribute("sp_pve_attack_ratio_magical_dark")]
        public short SpPveAttackRatioMagicalDark;
        [XmlAttribute("sp_pve_attack_ratio_magical_light")]
        public short SpPveAttackRatioMagicalLight;
        [XmlAttribute("sp_pve_attack_ratio_physical_dark")]
        public short SpPveAttackRatioPhysicalDark;
        [XmlAttribute("sp_pve_attack_ratio_physical_light")]
        public short SpPveAttackRatioPhysicalLight;
        [XmlAttribute("sp_pve_defend_ratio_magical_dark")]
        public short SpPveDefendRatioMagicalDark;
        [XmlAttribute("sp_pve_defend_ratio_magical_light")]
        public short SpPveDefendRatioMagicalLight;
        [XmlAttribute("sp_pve_defend_ratio_physical_dark")]
        public short SpPveDefendRatioPhysicalDark;
        [XmlAttribute("sp_pve_defend_ratio_physical_light")]
        public short SpPveDefendRatioPhysicalLight;
        [XmlAttribute("spvp_time_name")]
        public string SpvpTimeName;
        [XmlIgnore]
        public bool ShowPvpOptionArea { get; set; } = false;

        [XmlAttribute("show_pvp_option_area")]
        public string ShowPvpOptionAreaSerialize
        {
            get { return this.ShowPvpOptionArea ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.ShowPvpOptionArea = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.ShowPvpOptionArea = false;
                else
                    this.ShowPvpOptionArea = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool ShowPvpState { get; set; } = false;

        [XmlAttribute("show_pvp_state")]
        public string ShowPvpStateSerialize
        {
            get { return this.ShowPvpState ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.ShowPvpState = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.ShowPvpState = false;
                else
                    this.ShowPvpState = XmlConvert.ToBoolean(value);
            }
        }
        [XmlAttribute("pvp_option")]
        public byte PvpOption;
        [XmlAttribute("duel_option")]
        public byte DuelOption;
        [XmlIgnore]
        public bool IsCountPk { get; set; } = false;

        [XmlAttribute("is_countpk")]
        public string IsCountPkSerialize
        {
            get { return this.IsCountPk ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.IsCountPk = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.IsCountPk = false;
                else
                    this.IsCountPk = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool Prison { get; set; } = false;

        [XmlAttribute("prison")]
        public string PrisonSerialize
        {
            get { return this.Prison ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.Prison = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.Prison = false;
                else
                    this.Prison = XmlConvert.ToBoolean(value);
            }
        }
        [XmlAttribute("skill_prohibit_set_id")]
        public short SkillProhibiSetId;
        [XmlAttribute("max_user")]
        public short MaxUser;
        [XmlAttribute("max_move_broadcast_count")]
        public short MaxMoveBroadcastCount;
        [XmlAttribute("min_move_broadcast_range")]
        public short MinMoveBroadcastRange;
        [XmlIgnore]
        public bool NoMoveTwinMaxUser { get; set; } = false;

        [XmlAttribute("nomove_twinMaxUser")]
        public string NoMoveTwinMaxUserSerialize
        {
            get { return this.NoMoveTwinMaxUser ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.NoMoveTwinMaxUser = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.NoMoveTwinMaxUser = false;
                else
                    this.NoMoveTwinMaxUser = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool EnableChaseUserByTrace { get; set; } = false;

        [XmlAttribute("enable_chase_user_by_trace")]
        public string EnableChaseUserByTraceSerialize
        {
            get { return this.EnableChaseUserByTrace ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.EnableChaseUserByTrace = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.EnableChaseUserByTrace = false;
                else
                    this.EnableChaseUserByTrace = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool ExceptBuff { get; set; } = false;

        [XmlAttribute("except_buff")]
        public string ExceptBuffSerialize
        {
            get { return this.ExceptBuff ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.ExceptBuff = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.ExceptBuff = false;
                else
                    this.ExceptBuff = XmlConvert.ToBoolean(value);
            }
        }
        [XmlAttribute("min_attack_dist_chase_user_by_trace")]
        public float MinAttackDistChaseUserByTrace;
        [XmlAttribute("Op_Risen_coord_light")]
        public string OpRisenCoordLight;
        [XmlAttribute("Op_Risen_coord_dark")]
        public string OpRisenCoordDark;
        [XmlText]
        public string _name;
        [XmlIgnore]
        public string Name => _name.ToLower();
        [XmlIgnore]
        public bool IsInstance { get; private set; }

        [XmlAnyElement]
        public List<XmlElement> OtherElements;
    }
}
