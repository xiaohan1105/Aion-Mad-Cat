using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Network.Aion.Server;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    public class PlayerLvLimit : ITemplate
    {
        [XmlAttribute("level_limit")]
        public byte LevelLimit;
        [XmlElement("race")]
        public Race Race;
        [XmlElement("quest_id")]
        public ushort QuestId;
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("param")]
        public string Param;
        [XmlIgnore]
        public SP_SystemMessage SystemMessagePck;
        public int Id => 0;
        public string Name => string.Empty;

        public void PostDeserialize()
        {
            Desc = Utility.Normalize(Desc);
            if (Param != null)
                SystemMessagePck = new SP_SystemMessage(DataManager.Instance.Strings.GetData(Desc).Id, Param);
            else
                SystemMessagePck = new SP_SystemMessage(DataManager.Instance.Strings.GetData(Desc).Id);
        }
    }
}
