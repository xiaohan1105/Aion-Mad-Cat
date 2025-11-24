using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Enums
{
    [Flags]
    public enum PatternNonActionType
    {
        [XmlEnum("NONE")]
        None,
        [XmlEnum("NOT_COLLECTED_ITEMS")]
        NonCollectedItems
    }
}
