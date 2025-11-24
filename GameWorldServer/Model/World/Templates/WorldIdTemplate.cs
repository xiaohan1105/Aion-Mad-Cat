using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.World.Level.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    public class WorldIdTemplate : ITemplate
    {
        [XmlAttribute("id")]
        public int Id { get; set; }
        [XmlAttribute("name")]
        public string Name { get; set; }
        [XmlAttribute("size")]
        public ushort Size;
        [XmlAttribute("max_user")]
        public short MaxUser;
        [XmlAttribute("instance")]
        public bool IsInstance = false;
        [XmlAttribute("prison")]
        public bool Prison = false;
        [XmlAttribute("pvp_option")]
        public byte PvpOption;
        [XmlAttribute("duel_option")]
        public byte DuelOption;
        [XmlAttribute("item_prohibit_set_id")]
        public short ItemProhibitSetId;
        [XmlAttribute("looting_level")]
        public byte LootingLevel;
        [XmlAttribute("looting_auth")]
        public string LootingAuth;
        [XmlAttribute("reward_range")]
        public short RewardRange;
        [XmlAttribute("no_return_battlefield")]
        public bool NoReturnBattlefield = false;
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
        [XmlAttribute("unsummon_at_enter")]
        public bool UnSummonAtEnter = false;
        [XmlAttribute("level_type")]
        public LevelType LevelType = LevelType.Dimension2;

        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
        }
    }
}
