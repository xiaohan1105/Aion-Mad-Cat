using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class AbyssOwnerGrade
    {
        [XmlAttribute("start")]
        public int Start;
        [XmlAttribute("end")]
        public int End;
    }
}
