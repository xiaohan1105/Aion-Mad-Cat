using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums
{
    public enum SourceCategory
    {
        [XmlEnum("building")]
        Building,
        [XmlEnum("harvest_source")]
        Harvest_source,
        [XmlEnum("carpet")]
        Carpet,
        [XmlEnum("curtain")]
        Curtain,
        [XmlEnum("chair")]
        Chair,
        [XmlEnum("bed")]
        Bed,
        [XmlEnum("table")]
        Table,
        [XmlEnum("decoration")]
        Decoration,
        [XmlEnum("book")]
        Book,
        [XmlEnum("npc")]
        Npc,
        [XmlEnum("light")]
        Light,
        [XmlEnum("outlight")]
        Outlight

    }
}
