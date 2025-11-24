using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates
{
    public class BoundRadius
    {
        protected static BoundRadius m_default = null;
        public static BoundRadius Default 
        { 
            get
            {
                if (m_default == null)
                {
                    m_default = new BoundRadius
                    {
                        Front = 0,
                        Side = 0,
                        Upper = 0
                    };
                }
                return m_default;
            } 
        }
        [XmlElement("front")]
        public float Front;
        [XmlElement("side")]
        public float Side;
        [XmlElement("upper")]
        public float Upper;
        [XmlIgnore]
        public float Collision => MathF.Sqrt(Side * Front);
    }
}
