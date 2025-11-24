using MathCore;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Locations
{
    public class Point3
    {
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
        [XmlElement("z")]
        public float Z;
        [XmlIgnore]
        public Vector3F Position;
        public virtual void PostDeserialize()
        {
            Position = new Vector3F(X, Y, Z);
        }
    }
}
