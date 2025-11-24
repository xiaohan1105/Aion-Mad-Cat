using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Templates;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class ObjectSpawnInfo : IVisibleObjectTemplate
    {
        [XmlElement("id")]
        public int Id;
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("editor_id")]
        public ushort EditorId;
        [XmlElement("pos_x")]
        public float Pos_X;
        [XmlElement("pos_y")]
        public float Pos_Y;
        [XmlElement("pos_z")]
        public float Pos_Z;
        [XmlElement("clickable")]
        public bool Clickable;
        [XmlElement("closeable")]
        public bool Closeable;
        [XmlElement("is_opened")]
        public bool IsOpened;
        [XmlElement("auto_close_time")]
        public int AutoCloseTime;
        [XmlElement("key_name")]
        public string KeyName;
        public int ModelId => 300001;
        public int NameId => 0;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            KeyName = Utility.Normalize(KeyName);
        }
    }
}
