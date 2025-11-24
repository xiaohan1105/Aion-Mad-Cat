using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Client.Npcs
{
    [XmlRoot(ElementName = "npc_tribe_relations")]
    public class ClientTribes : IGameWorldTemplateFile
    {
        [XmlElement("tribe")]
        public List<TribeRelation> TribeRelations;
        [XmlIgnore]
        string _name;

        public override int Size => TribeRelations.Count;

        public override string Name => _name;

        public override void PostDeserialize(string name)
        {
            _name = name;
        }
    }
    public class TribeRelation
    {
        [XmlAttribute("Tribe")]
        public string TribeName;
        [XmlElement("aggressive")]
        public string AggressiveString = null;
        public bool AggressiveStringSpecified { get => AggressiveString != null; }
        [XmlElement("hostile")]
        public string HostileString = null;
        public bool HostileStringSpecified { get => HostileString != null; }
        [XmlElement("neutral")]
        public string NeutralString = null;
        public bool NeutralStringSpecified { get => NeutralString != null; }
        [XmlElement("friendly")]
        public string FriendlyString = null;
        public bool FriendlyStringSpecified { get => FriendlyString != null; }
        [XmlElement("support")]
        public string SupportString = null;
        public bool SupportStringSpecified { get => SupportString != null; }
        [XmlElement("none")]
        public string NoneString = null;
        public bool NoneStringSpecified { get => NoneString != null; }
        [XmlElement("base_tribe")]
        public string BaseTribeString = null;
        public bool BaseTribeStringSpecified { get => BaseTribeString != null; }
    }
}
