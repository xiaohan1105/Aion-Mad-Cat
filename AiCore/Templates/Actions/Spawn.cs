using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Actions
{
    public class Spawn : AAction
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
        [DesignerEnum("spawn_location_type", "spawn_location_type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("spawn_location_type")]
        public SpawnLocationType SpawnLocationType { get; set; }
        [DesignerFloat("x", "x", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0f, 4096, 0.001f, 3, "meter")]
        [XmlElement("x")]
        public float X { get; set; }
        [DesignerFloat("y", "y", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0f, 4096, 0.001f, 3, "meter")]
        [XmlElement("y")]
        public float Y { get; set; }
        [DesignerFloat("z", "z", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0f, 4096, 0.001f, 3, "meter")]
        [XmlElement("z")]
        public float Z { get; set; }
        [DesignerShort("dir", "dir", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 360, 1, "deg")]
        [XmlElement("dir")]
        public short Dir { get; set; }
        [DesignerShort("spawn_range", "spawn_range", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, short.MaxValue, 1, "meter")]
        [XmlElement("spawn_range")]
        public short SpawnRange { get; set; }
        [DesignerInteger("live_time", "live_time", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "milli sec")]
        [XmlElement("live_time")]
        public int LiveTime { get; set; }
        [DesignerBoolean("despawn_at_attack_state", "despawn_at_attack_state", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("despawn_at_attack_state")]
        public bool DespawnAtAttackState { get; set; }
        [DesignerBoolean("is_aerial_spawn", "is_aerial_spawn", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("is_aerial_spawn")]
        public bool IsAerialSpawn { get; set; }
        [DesignerBoolean("except_specialize", "except_specialize", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("except_specialize")]
        public bool ExceptSpecialize { get; set; }
        [DesignerString("pathname", "pathname", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("pathname")]
        public string PathName { get; set; }
    }
}
