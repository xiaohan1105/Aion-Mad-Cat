using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class PlayCutsceneByUserIndicator : AAction
    {
        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public UserIndicator Target { get; set; }
        [DesignerShort("cutscene_id", "cutscene_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, short.MaxValue, 1, "Point")]
        [XmlElement("cutscene_id")]
        public short CutsceneId { get; set; }
        [DesignerInteger("quest_id", "quest_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Point")]
        [XmlElement("quest_id")]
        public int QuestId { get; set; }
        [DesignerEnum("play_target_type", "play_target_type", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("play_target_type")]
        public PlayTargetIndicator PlayTargetType { get; set; }
        [DesignerString("teleport_alias", "teleport_alias", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("teleport_alias")]
        public string TeleportAlias { get; set; }
        public PlayCutsceneByUserIndicator() : base("PlayCutsceneByUserIndicator ", "PlayCutsceneByUserIndicator")
        {

        }
    }
}
