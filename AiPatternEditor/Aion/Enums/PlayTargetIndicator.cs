using System.Xml.Serialization;

namespace AiPatternEditor.Aion.Enums
{
    public enum PlayTargetIndicator
    {
        [XmlEnum("CUTSCENE_PLAY_TO_USER")]
        CutscenePlayToUser,
        [XmlEnum("CUTSCENE_PLAY_TO_PARTY")]
        CutscenePlayToParty,
        [XmlEnum("CUTSCENE_PLAY_TO_ALLIANCE")]
        CutscenePlayToAlliance,
    }
}
