using GeoLevelEditorCore.Util;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace GeoLevelEditorCore.Models
{
    [XmlRoot("clientzones")]
    public class ClientZones
    {
        [XmlElement("subzones")]
        public SubZones SubZones;
        [XmlElement("attributes")]
        public Attributes Attributes;
        [XmlElement("limitareas")]
        public LimitAreas LimitAreas;
        [XmlAnyElement]
        public List<XmlElement> OtherElements;
        public int GetSize()
        {
            return SubZones.Zones.Count;
        }

        public void PostDeserialize()
        {
            SubZones.PostDeserialize();
        }
    }
}
