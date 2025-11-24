using AiPatternEditor.Enums;
using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class SpawnOnMultiTarget : AAction
    {
        [DesignerEnum("spawn_id", "spawn_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("spawn_id")]
        public SpawnId SpawnId { get; set; }
        [DesignerString("npc_nameid", "npc_nameid", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("npc_nameid")]
        public string NpcNameId { get; set; }
        [DesignerByte("num_to_spawn", "num_to_spawn", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, byte.MaxValue, 1, "count")]
        [XmlElement("num_to_spawn")]
        public byte NumToSpawn { get; set; }
        [DesignerShort("spawn_range", "spawn_range", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, short.MaxValue, 1, "meter")]
        [XmlElement("spawn_range")]
        public short SpawnRange { get; set; }
        [DesignerInteger("live_time", "live_time", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "milli sec")]
        [XmlElement("live_time")]
        public int LiveTime { get; set; }
        [DesignerBoolean("despawn_at_attack_state", "despawn_at_attack_state", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("despawn_at_attack_state")]
        public bool DespawnAtAttackState { get; set; }
        [DesignerEnum("order_in_attacker_list", "order_in_attacker_list", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("order_in_attacker_list")]
        public OrderIndicator OrderInAttackerList { get; set; }
        [DesignerInteger("valid_distance", "valid_distance", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "meter")]
        [XmlElement("valid_distance")]
        public int ValidDistance { get; set; }
        [DesignerBoolean("attack_target_after_spawn", "attack_target_after_spawn", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("attack_target_after_spawn")]
        public bool AttackTargetAfterSpawn { get; set; }
        [DesignerInteger("hatepoints_to_add", "hatepoints_to_add", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "milli sec")]
        [XmlElement("hatepoints_to_add")]
        public int HatePointsToAdd { get; set; }
        public SpawnOnMultiTarget() : base("SpawnOnMultiTarget ", "SpawnOnMultiTarget")
        {

        }
    }
}
