using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ClientLevelConverter.Enums
{
    public enum Type
    {
        [XmlEnum("SP")]
        SpawnPoint,
        Entity,//Editor id
        SeedPoint,
        Location,//Alias
        OccluderArea,
        Shape,
        SoundSpot,
        Group,
        [XmlEnum("MP")]
        MPoint,
        Portal,
        VisArea,
        DP,
        StartPoint,
        SimpleEntity,
        RandomAmbient,
    }
}
