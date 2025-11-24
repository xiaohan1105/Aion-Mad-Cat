using Common.Utilities;
using MathCore;
using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class LocationTemplate : ICloneable
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("count")]
        public int Count;
        [XmlElement("editor_id")]
        public ushort EditorId;
        [XmlElement("editor_classname")]
        public string EditorClassName;
        [XmlElement("pos")]
        public SpawnPosition Position;
        [XmlElement("dir")]
        public short Dir;
        [XmlElement("way_point_name")]
        public string[] WayPointNames;

        [XmlIgnore]
        protected Vector3F m_positionV = Vector3F.Zero;
        public virtual Vector3F PositionV => m_positionV;
        public virtual void PostDeserialize()
        {
            m_positionV = new Vector3F(Position.X, Position.Y, Position.Z);
            if (WayPointNames != null)
            {
                for (int i = 0; i < WayPointNames.Length; i++)
                {
                    WayPointNames[i] = Utility.Normalize(WayPointNames[i]);
                }
            }
        }
        public object Clone()
        {
            return new LocationTemplate
            {
                Count = this.Count,
                Dir = this.Dir,
                EditorClassName = this.EditorClassName,
                EditorId = this.EditorId,
                Name = this.Name,
                Position = this.Position,
                WayPointNames = this.WayPointNames
            };
        }
    }
}
