using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Abyss.Artifact.Templates
{
    public class ArtifactTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("world")]
        public string World;
        [XmlIgnore]
        public uint WorldId;
        [XmlElement("abyss_id")]
        public int AbyssId;
        [XmlArray("artifact_fee")]
        [XmlArrayItem("data")]
        public ArtifactFee[] ArtifactFee;
        [XmlElement("skill_name")]
        public string SkillName;
        [XmlElement("skill_fire_type")]
        public string SkillFireType;
        [XmlElement("initial_time")]
        public int InitialTime;
        [XmlElement("cool_time")]
        public int CoolTime;
        [XmlElement("effect_repeat_count")]
        public int EffectRepeatCount;
        [XmlElement("effect_repeat_interval")]
        public int EffectRepeatInterval;
        [XmlElement("casting_delay")]
        public int CastingDelay;
        [XmlElement("effect_core_casting_delay")]
        public int EffectCoreCastingDelay;
        [XmlElement("casting_effect")]
        public string CastingEffect;
        [XmlElement("fire_effect")]
        public string FireEffect;
        [XmlElement("fire_esq_play_time")]
        public int FireEsqPlayTime;
        [XmlElement("effect_core_light")]
        public string EffectCoreLight;
        [XmlElement("effect_core_dark")]
        public string EffectCoreDark;
        [XmlElement("effect_core_dragon")]
        public string EffectCoreDragon;
        [XmlElement("desc_artifact_skill")]
        public string DescArtifactSkill;
        [XmlElement("desc_artifact_effect")]
        public string DescArtifactEffect;
        [XmlElement("desc_artifact_area")]
        public string DescArtifactArea;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            World = Utility.Normalize(World);
            WorldId = (uint)DataManager.Instance.WorldIdTemplates[World].Id;
            SkillName = Utility.Normalize(SkillName);
            SkillFireType = Utility.Normalize(SkillFireType);
            CastingEffect = Utility.Normalize(CastingEffect);
            FireEffect = Utility.Normalize(FireEffect);
            EffectCoreLight = Utility.Normalize(EffectCoreLight);
            EffectCoreDark = Utility.Normalize(EffectCoreDark);
            DescArtifactSkill = Utility.Normalize(DescArtifactSkill);
            DescArtifactEffect = Utility.Normalize(DescArtifactEffect);
            DescArtifactArea = Utility.Normalize(DescArtifactArea);
        }
    }
    public class ArtifactFee
    {
        [XmlElement("artifact_fee_type")]
        public string ArtifactFeeType;
        [XmlElement("artifact_fee")]
        public long ArtifactFeeCount;
    }
}
