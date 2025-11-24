using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Abyss.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Abyss.Templates
{
    public class AbyssTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("world")]
        public string World;
        [XmlIgnore]
        public uint WorldId;
        [XmlElement("value")]
        public short Value;
        [XmlElement("abyss_type")]
        public AbyssType AbyssType;
        [XmlElement("main_abyss_id")]
        public ushort MainAbyssId;
        [XmlElement("siege_skill")]
        public string siege_skill;
        [XmlElement("siege_skill_level")]
        public ushort siege_skill_level;
        [XmlElement("siege_skill_fire_type")]
        public string siege_skill_fire_type;
        [XmlElement("door_repair_fee_type")]
        public string DoorRepairFeeType;
        [XmlElement("door_repair_fee")]
        public ushort DoorRepairFee;
        [XmlElement("door_repair_fee_cooltime")]
        public ushort DoorRepairFeeCooltime;
        [XmlElement("door_repair_hp")]
        public int DoorRepairHp;
        [XmlElement("map_layer")]
        public byte MapLayer;
        #region Mails
        //#region Occupy
        //[XmlElement("occupy_mail_sender_light")]
        //public string OccupyMailSenderLight;
        //[XmlElement("occupy_mail_sender_dark")]
        //public string OccupyMailSenderDark;
        //[XmlElement("occupy_mail_title_light")]
        //public string OccupyMailTitleLight;
        //[XmlElement("occupy_mail_title_dark")]
        //public string OccupyMailTitleDark;
        //[XmlElement("occupy_mail_header_light")]
        //public string OccupyMailHeaderLight;
        //[XmlElement("occupy_mail_header_dark")]
        //public string OccupyMailHeaderDark;
        //[XmlElement("occupy_mail_body_light")]
        //public string OccupyMailBodyLight;
        //[XmlElement("occupy_mail_body_dark")]
        //public string OccupyMailBodyDark;
        //[XmlElement("occupy_mail_tail_light")]
        //public string OccupyMailTailLight;
        //[XmlElement("occupy_mail_tail_dark")]
        //public string OccupyMailTailDark;
        //#endregion
        //#region Defense
        //[XmlElement("defense_mail_sender_light")]
        //public string DefenseMailSenderLight;
        //[XmlElement("defense_mail_sender_dark")]
        //public string DefenseMailSenderDark;
        //[XmlElement("defense_mail_title_light")]
        //public string DefenseMailTitleLight;
        //[XmlElement("defense_mail_title_dark")]
        //public string DefenseMailTitleDark;
        //[XmlElement("defense_mail_header_light")]
        //public string DefenseMailHeaderLight;
        //[XmlElement("defense_mail_header_dark")]
        //public string DefenseMailHeaderDark;
        //[XmlElement("defense_mail_body_light")]
        //public string DefenseMailBodyLight;
        //[XmlElement("defense_mail_body_dark")]
        //public string DefenseMailBodyDark;
        //[XmlElement("defense_mail_tail_light")]
        //public string DefenseMailTailLight;
        //[XmlElement("defense_mail_tail_dark")]
        //public string DefenseMailTailDark;
        //#endregion
        //#region Protect
        //[XmlElement("protect_mail_sender_light")]
        //public string ProtectMailSenderLight;
        //[XmlElement("protect_mail_sender_dark")]
        //public string ProtectMailSenderDark;
        //[XmlElement("protect_mail_title_light")]
        //public string ProtectMailTitleLight;
        //[XmlElement("protect_mail_title_dark")]
        //public string ProtectMailTitleDark;
        //[XmlElement("protect_mail_header_light")]
        //public string ProtectMailHeaderLight;
        //[XmlElement("protect_mail_header_dark")]
        //public string ProtectMailHeaderDark;
        //[XmlElement("protect_mail_body_light")]
        //public string ProtectMailBodyLight;
        //[XmlElement("protect_mail_body_dark")]
        //public string ProtectMailBodyDark;
        //[XmlElement("protect_mail_tail_light")]
        //public string ProtectMailTailLight;
        //[XmlElement("protect_mail_tail_dark")]
        //public string ProtectMailTailDark;
        //#endregion
        //#region Defender
        //[XmlElement("defender_mail_sender_light")]
        //public string DefenderMailSenderLight;
        //[XmlElement("defender_mail_sender_dark")]
        //public string DefenderMailSenderDark;
        //[XmlElement("defender_mail_title_light")]
        //public string DefenderMailTitleLight;
        //[XmlElement("defender_mail_title_dark")]
        //public string DefenderMailTitleDark;
        //[XmlElement("defender_mail_header_light")]
        //public string DefenderMailHeaderLight;
        //[XmlElement("defender_mail_header_dark")]
        //public string DefenderMailHeaderDark;
        //[XmlElement("defender_mail_body_light")]
        //public string DefenderMailBodyLight;
        //[XmlElement("defender_mail_body_dark")]
        //public string DefenderMailBodyDark;
        //[XmlElement("defender_mail_tail_light")]
        //public string DefenderMailTailLight;
        //[XmlElement("defender_mail_tail_dark")]
        //public string DefenderMailTailDark;
        //#endregion
        //#region Empty
        //[XmlElement("empty_mail_sender_light")]
        //public string EmptyMailSenderLight;
        //[XmlElement("empty_mail_sender_dark")]
        //public string EmptyMailSenderDark;
        //[XmlElement("empty_mail_title_light")]
        //public string EmptyMailTitleLight;
        //[XmlElement("empty_mail_title_dark")]
        //public string EmptyMailTitleDark;
        //[XmlElement("empty_mail_header_light")]
        //public string EmptyMailHeaderLight;
        //[XmlElement("empty_mail_header_dark")]
        //public string EmptyMailHeaderDark;
        //[XmlElement("empty_mail_body_light")]
        //public string EmptyMailBodyLight;
        //[XmlElement("empty_mail_body_dark")]
        //public string EmptyMailBodyDark;
        //[XmlElement("empty_mail_tail_light")]
        //public string EmptyMailTailLight;
        //[XmlElement("empty_mail_tail_dark")]
        //public string EmptyMailTailDark;
        //#endregion
        //#region Fail
        //[XmlElement("fail_mail_sender_light")]
        //public string FailMailSenderLight;
        //[XmlElement("fail_mail_sender_dark")]
        //public string FailMailSenderDark;
        //[XmlElement("fail_mail_title_light")]
        //public string FailMailTitleLight;
        //[XmlElement("fail_mail_title_dark")]
        //public string FailMailTitleDark;
        //[XmlElement("fail_mail_header_light")]
        //public string FailMailHeaderLight;
        //[XmlElement("fail_mail_header_dark")]
        //public string FailMailHeaderDark;
        //[XmlElement("fail_mail_body_light")]
        //public string FailMailBodyLight;
        //[XmlElement("fail_mail_body_dark")]
        //public string FailMailBodyDark;
        //[XmlElement("fail_mail_tail_light")]
        //public string FailMailTailLight;
        //[XmlElement("fail_mail_tail_dark")]
        //public string FailMailTailDark;
        //#endregion
        //#region Trial Occupy
        //[XmlElement("trial_occupy_mail_sender_light")]
        //public string TrialOccupyMailSenderLight;
        //[XmlElement("trial_occupy_mail_sender_dark")]
        //public string TrialOccupyMailSenderDark;
        //[XmlElement("trial_occupy_mail_title_light")]
        //public string TrialOccupyMailTitleLight;
        //[XmlElement("trial_occupy_mail_title_dark")]
        //public string TrialOccupyMailTitleDark;
        //[XmlElement("trial_occupy_mail_header_light")]
        //public string TrialOccupyMailHeaderLight;
        //[XmlElement("trial_occupy_mail_header_dark")]
        //public string TrialOccupyMailHeaderDark;
        //[XmlElement("trial_occupy_mail_body_light")]
        //public string TrialOccupyMailBodyLight;
        //[XmlElement("trial_occupy_mail_body_dark")]
        //public string TrialOccupyMailBodyDark;
        //[XmlElement("trial_occupy_mail_tail_light")]
        //public string TrialOccupyMailTailLight;
        //[XmlElement("trial_occupy_mail_tail_dark")]
        //public string TrialOccupyMailTailDark;
        //#endregion
        //#region Trial Defender
        //[XmlElement("trial_defender_mail_sender_light")]
        //public string TrialDefenderMailSenderLight;
        //[XmlElement("trial_defender_mail_sender_dark")]
        //public string TrialDefenderMailSenderDark;
        //[XmlElement("trial_defender_mail_title_light")]
        //public string TrialDefenderMailTitleLight;
        //[XmlElement("trial_defender_mail_title_dark")]
        //public string TrialDefenderMailTitleDark;
        //[XmlElement("trial_defender_mail_header_light")]
        //public string TrialDefenderMailHeaderLight;
        //[XmlElement("trial_defender_mail_header_dark")]
        //public string TrialDefenderMailHeaderDark;
        //[XmlElement("trial_defender_mail_body_light")]
        //public string TrialDefenderMailBodyLight;
        //[XmlElement("trial_defender_mail_body_dark")]
        //public string TrialDefenderMailBodyDark;
        //[XmlElement("trial_defender_mail_tail_light")]
        //public string TrialDefenderMailTailLight;
        //[XmlElement("trial_defender_mail_tail_dark")]
        //public string TrialDefenderMailTailDark;
        //#endregion
        //#region Luna Occupy
        //[XmlElement("luna_occupy_mail_sender_light")]
        //public string LunaOccupyMailSenderLight;
        //[XmlElement("luna_occupy_mail_sender_dark")]
        //public string LunaOccupyMailSenderDark;
        //[XmlElement("luna_occupy_mail_title_light")]
        //public string LunaOccupyMailTitleLight;
        //[XmlElement("luna_occupy_mail_title_dark")]
        //public string LunaOccupyMailTitleDark;
        //[XmlElement("luna_occupy_mail_header_light")]
        //public string LunaOccupyMailHeaderLight;
        //[XmlElement("luna_occupy_mail_header_dark")]
        //public string LunaOccupyMailHeaderDark;
        //[XmlElement("luna_occupy_mail_body_light")]
        //public string LunaOccupyMailBodyLight;
        //[XmlElement("luna_occupy_mail_body_dark")]
        //public string LunaOccupyMailBodyDark;
        //[XmlElement("luna_occupy_mail_tail_light")]
        //public string LunaOccupyMailTailLight;
        //[XmlElement("luna_occupy_mail_tail_dark")]
        //public string LunaOccupyMailTailDark;
        //#endregion
        //#region Luna Defender
        //[XmlElement("luna_defender_mail_sender_light")]
        //public string LunaDefenderMailSenderLight;
        //[XmlElement("luna_defender_mail_sender_dark")]
        //public string LunaDefenderMailSenderDark;
        //[XmlElement("luna_defender_mail_title_light")]
        //public string LunaDefenderMailTitleLight;
        //[XmlElement("luna_defender_mail_title_dark")]
        //public string LunaDefenderMailTitleDark;
        //[XmlElement("luna_defender_mail_header_light")]
        //public string LunaDefenderMailHeaderLight;
        //[XmlElement("luna_defender_mail_header_dark")]
        //public string LunaDefenderMailHeaderDark;
        //[XmlElement("luna_defender_mail_body_light")]
        //public string LunaDefenderMailBodyLight;
        //[XmlElement("luna_defender_mail_body_dark")]
        //public string LunaDefenderMailBodyDark;
        //[XmlElement("luna_defender_mail_tail_light")]
        //public string LunaDefenderMailTailLight;
        //[XmlElement("luna_defender_mail_tail_dark")]
        //public string LunaDefenderMailTailDark;
        //#endregion
        #endregion
        //TODO rewards
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            World = Utility.Normalize(World);
            WorldId = (uint)DataManager.Instance.WorldIdTemplates[World].Id;
            siege_skill = Utility.Normalize(siege_skill);
            siege_skill_fire_type = Utility.Normalize(siege_skill_fire_type);
        }
    }
}
