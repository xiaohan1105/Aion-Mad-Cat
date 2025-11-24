using Crytek.FileFormats.Pak;
using MathCore;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace Crytek.FileFormats.Xml
{
    [XmlRoot("Mission")]
    public class Mission
    {
        [XmlElement("Objects")]
        public Objects Objects;
    }
    public class Objects
    {
        [XmlElement("Entity")]
        public List<Entity> Entities;
    }
    public class Entity
    {
        [XmlAttribute("EntityId")]
        public int EntityId;
        [XmlAttribute("Name")]
        public string Name;
        [XmlAttribute("Pos")]
        public string _pos;
        [XmlIgnore]
        public Vector3F Position => Vector3F.Parse(_pos);
        [XmlAttribute("Angles")]
        public string _angles; // rotation
        [XmlIgnore]
        public Vector3F Angles => Vector3F.Parse(_angles);
        [XmlIgnore]
        public Matrix4F Matrix
        {
            get
            {
                if (_angles != null)
                    return Matrix4F.CreateFromYawPitchRoll(MathFunctions.DegToRad(Angles.X), MathFunctions.DegToRad(Angles.Y), MathFunctions.DegToRad(Angles.Z)) * Matrix4F.CreateTranslation(Position);
                else
                    return Matrix4F.Identity * Matrix4F.CreateTranslation(Position);
            }
        }
        [XmlAttribute("EntityClass")]
        public string EntityClass;
        [XmlElement("Properties")]
        public Properties Properties;
    }
    public class Properties
    {
        [XmlAttribute("object_AnimatedModel")]
        public string ObjectAnimatedModel; // cga filename
        [XmlElement("Server")]
        public Server Server;
    }
    public class Server
    {
        [XmlAttribute("bClickable")]
        public bool bClickable;
        [XmlAttribute("bCloseable")]
        public bool bCloseable;
        [XmlAttribute("bOneWay")]
        public bool bOneWay;
        [XmlAttribute("bOpened")]
        public bool bOpened;
        [XmlAttribute("Key")]
        public string Key;
    }
    public class DoorLoader
    {
        public List<Entity> DoorEntryList = new List<Entity>();
        public DoorLoader(DirManager levelDir, string levelFolder = "")
        {
            XmlSerializer ser = new XmlSerializer(typeof(Mission));
            using (var stream = levelDir.OpenFile(Path.Combine(levelFolder, "mission_mission0.xml")))
            {
                Mission mission = (Mission)ser.Deserialize(stream);
                var doors = mission.Objects.Entities.Where(e => e.EntityClass == "Door").ToList();
                DoorEntryList.AddRange(doors);
            }
        }
    }
}
