using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace WorldInfoGenerator.Models
{
    [XmlRoot("worlds")]
    public class ServerWorlds
    {
        [XmlElement("world")]
        public List<ServerWorld> Worlds;

        public ServerWorlds()
        {
            Worlds = new List<ServerWorld>();
        }
    }
    [XmlRoot("world")]
    public class ServerWorld
    {
        int _size;
        [XmlAttribute("id")]
        public int Id;
        [XmlAttribute("name")]
        public string Name;
        [XmlAttribute("size")]
        public int Size
        {
            get => _size;
            set
            {
                if(value == default)
                {
                    _size = 3072;
                }
                else
                {
                    _size = value;
                }
            }
        }
        [XmlAttribute("max_user")]
        public short MaxUser;
        public bool MaxUserSpecified { get => MaxUser > 0; }
        [XmlAttribute("instance")]
        public bool IsInstance = true;
        public bool IsInstanceSpecified { get => Name.StartsWith("id"); }
        [XmlAttribute("prison")]
        public bool Prison;
        public bool PrisonSpecified { get => Prison; }
        [XmlAttribute("pvp_option")]
        public byte PvpOption;
        public bool PvpOptionSpecified { get => PvpOption > 0; }
        [XmlAttribute("duel_option")]
        public byte DuelOption;
        public bool DuelOptionSpecified { get => DuelOption > 0; }
        [XmlAttribute("item_prohibit_set_id")]
        public short ItemProhibitSetId;
        public bool ItemProhibitSetIdSpecified { get => ItemProhibitSetId > 0; }
        [XmlAttribute("looting_level")]
        public byte LootingLevel;
        public bool LootingLevelSpecified { get => LootingLevel > 0; }
        [XmlAttribute("looting_auth")]
        public string LootingAuth;
        public bool LootingAuthSpecified { get => LootingAuth != ""; }
        [XmlAttribute("reward_range")]
        public short RewardRange;
        public bool RewardRangeSpecified { get => RewardRange > 0; }
        [XmlAttribute("no_return_battlefield")]
        public bool NoReturnBattlefield;
        public bool NoReturnBattlefieldSpecified { get => NoReturnBattlefield; }
        [XmlAttribute("hidden_twin_count")]
        public short HiddenTwinCount;
        public bool HiddenTwinCountSpecified { get => HiddenTwinCount > 0; }
        [XmlAttribute("beginner_hidden_twin_count")]
        public short BeginnerHiddenTwinCount;
        public bool BeginnerHiddenTwinCountSpecified { get => BeginnerHiddenTwinCount > 0; }
        [XmlAttribute("beginner_twin_count")]
        public short BeginnerTwinCount;
        public bool BeginnerTwinCountSpecified { get => BeginnerTwinCount > 0; }
        [XmlAttribute("twin_count")]
        public short TwinCount;
        public bool TwinCountSpecified { get => TwinCount > 0; }
        [XmlAttribute("cool_time")]
        public short CoolTime;
        public bool CoolTimeSpecified { get => CoolTime > 0; }
        [XmlAttribute("unsummon_at_enter")]
        public bool UnSummonAtEnter;
        public bool UnSummonAtEnterSpecified { get => UnSummonAtEnter; }
    }
}
