using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ZonePreViewer.Models
{
    public class NpcInfos
    {
        [XmlElement("npc_info")]
        public List<NpcInfo> Infos;
    }
    public class NpcInfo
    {
        [XmlElement("movetype")]
        public bool MoveType;
        [XmlElement("nameid")]
        public int NameId;
        [XmlElement("condition_info")]
        public string ConditionInfo;
        [XmlElement("select_prob")]
        public int SelectProb;
        [XmlElement("pos")]
        public Pos Pos;
    }
    public class Pos
    {
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
        [XmlElement("z")]
        public float Z;
    }
}
