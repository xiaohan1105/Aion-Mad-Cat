using Common.Utilities;
using MathCore;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class PartyMemberLocation : LocationTemplate
    {
        [XmlElement("part_name")]
        public string PartName;
        [XmlElement("offsetx")]
        public float OffsetX;
        [XmlElement("offsety")]
        public float OffsetY;
        [XmlElement("offsetz")]
        public float OffsetZ;
        [XmlElement("filltime")]
        public int Filltime;
        [XmlElement("filltime_ex")]
        public int FilltimeEx;

        [XmlIgnore]
        public Vector3F OffsetV;
        [XmlIgnore]
        public PartyNpcSpawnPoint PartyNpcSpawn;

        public virtual void PostDeserialize(PartyNpcSpawnPoint partyNpcSpawnPoint)
        {
            PartyNpcSpawn = partyNpcSpawnPoint;
            PartName = Utility.Normalize(PartName);
            OffsetV = new Vector3F(OffsetX, OffsetY, OffsetZ);
            if (m_positionV == Vector3F.Zero)
            {
                m_positionV = partyNpcSpawnPoint.PositionV;
            }
        }
    }
}
