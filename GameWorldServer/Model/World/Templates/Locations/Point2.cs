using MathCore;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Locations
{
    public class Point2
    {
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
        [XmlIgnore]
        public Vector2F Position;
        public virtual void PostDeserialize()
        {
            Position = new Vector2F(X, Y);
        }
    }
}
