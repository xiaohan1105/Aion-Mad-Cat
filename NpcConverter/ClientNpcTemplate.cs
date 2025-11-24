using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace NpcConverter
{
    [XmlRoot("npc_clients")]
    public class ClientNpcTemplates
    {
        [XmlElement("npc_client")]
        public List<ClientNpcTemplate> Templates;
    }
    public class ClientNpcTemplate
    {
        [XmlElement("id")]
        public int Id;
        [XmlElement("name")]
        public string m_name;
        [XmlElement("desc")]
        public string Description;
        [XmlElement("npc_title")]
        public string NpcTitle;
        [XmlElement("idle_animation")]// -> init_state
        public string idle_animation;
        [XmlElement("visible_equipments")]
        public NpcEquipments VisibleEquipments;
        [XmlElement("bound_radius")]
        public BoundRadius BoundRadius;
        [XmlElement("move_speed_normal_walk")]
        public float MoveSpeedNormalWalk;
        [XmlElement("move_speed_normal_run")]
        public float MoveSpeedNormalRun;
        [XmlElement("move_speed_combat_run")]
        public float MoveSpeedCombatRun;
        [XmlElement("pushed_range")]
        public float pushed_range;
        [XmlElement("dual")]
        public short dual;
        [XmlElement("level")]
        public byte level;
        [XmlElement("exp")]
        public string m_exp;
        [XmlElement("dp")]
        public short dp;
        [XmlElement("max_hp")]
        public int max_hp;
        [XmlElement("hpgauge_level")]
        public int hpgauge_level;
        [XmlElement("hp_regen")]
        public int hp_regen;
        [XmlElement("physical_attack")]
        public int physical_attack;
        [XmlElement("physical_defend")]
        public int physical_defend;
        [XmlElement("magical_attack")]
        public int magical_attack;
        [XmlElement("magical_defend")]
        public int magical_defend;
        [XmlElement("magical_resist")]
        public int magical_resist;
        [XmlElement("min_damage")]
        public int min_damage;
        [XmlElement("max_damage")]
        public int max_damage;
        [XmlElement("magical_skill_boost")]
        public int magical_skill_boost;
        [XmlElement("magical_skill_boost_resist")]
        public int magical_skill_boost_resist;
        [XmlElement("hit_count")]
        public int hit_count;
        [XmlElement("attack_delay")]
        public int attack_delay;
        [XmlElement("hit_accuracy")]
        public int hit_accuracy;
        [XmlElement("magical_hit_accuracy")]
        public int magical_hit_accuracy;
        [XmlElement("critical")]
        public int critical;
        [XmlElement("magical_critical")]
        public int magical_critical;
        [XmlElement("concentration")]
        public int concentration;
        [XmlElement("dodge")]
        public int dodge;
        [XmlElement("parry")]
        public int parry;
        [XmlElement("block")]
        public int block;
        [XmlElement("dp_reduce")]
        public int dp_reduce;
        [XmlElement("abyss_point")]
        public int abyss_point;
        [XmlElement("abyss_rank")]
        public int abyss_rank;
        [XmlElement("cancel_level")]
        public int cancel_level;
        [XmlElement("ai_name")]
        public string AiName;
        [XmlElement("quest_ai_name")]
        public string QuestAiName;
        [XmlElement("tribe")]
        public string Tribe;
        [XmlElement("race_type")]
        public string RaceType;
        [XmlElement("npc_function_type")]
        public string m_npcFunctionType;
        [XmlElement("max_enemy_count")]
        public short max_enemy_count;
        [XmlElement("sensory_range")]
        public float SensoryRange;
        [XmlElement("sensory_range_short")]
        public float sensory_range_short;
        [XmlElement("sensory_angle")]
        public short SensoryAngle;
        [XmlElement("talking_distance")]
        public float TalkingDistance;
        [XmlElement("airlines_name")]
        public string AirlinesName;
        [XmlElement("skills")]
        public XmlElement NpcSkills;
        [XmlElement("items_info")]
        public XmlElement ItemsInfos;
        [XmlElement("trade_info")]//TODO extra_currency_trade_info, abyss_trade_info
        public XmlElement TradeInfo;
        [XmlElement("abyss_trade_info")]//TODO extra_currency_trade_info, abyss_trade_info
        public XmlElement AbyssTradeInfo;
        [XmlElement("extra_currency_trade_info")]//TODO extra_currency_trade_info, abyss_trade_info
        public XmlElement ExtraCurrencyTradeInfo;

        [XmlAnyElement]
        public List<XmlElement> OtherElements;
    }
    public class BoundRadius
    {
        [XmlElement("front")]
        public float Front;
        [XmlElement("side")]
        public float Side;
        [XmlElement("upper")]
        public float Upper;
        [XmlIgnore]
        public float Collision => MathF.Sqrt(Side * Front);
    }
    public class NpcEquipments
    {
        [XmlElement("torso")]
        public string Torso;
        [XmlElement("leg")]
        public string Leg;
        [XmlElement("foot")]
        public string Foot;
        [XmlElement("shoulder")]
        public string Shoulder;
        [XmlElement("glove")]
        public string Glove;
        [XmlElement("main")]
        public string Main;
        [XmlElement("sub")]
        public string Sub;
    }
}
