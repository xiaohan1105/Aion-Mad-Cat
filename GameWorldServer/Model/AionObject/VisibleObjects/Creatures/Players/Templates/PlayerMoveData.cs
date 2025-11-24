using Common.Models;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    [XmlRoot("pcs")]
    public class PlayerMoveData : ITemplateFile<PlayerMoveData>, ITemplate
    {
        public List<PlayerMoveData> Templates => new List<PlayerMoveData>(new PlayerMoveData[] { this });
        [XmlElement("pc_move_speed_normal_mode")]
        public float NormalMoveSpeed;
        [XmlElement("pc_move_speed_combat_mode")]
        public float CombatMoveSpeed;
        [XmlElement("pc_bound_radius")]
        public BoundRadius BoundRadius;

        public int Id => 0;
        public string Name => string.Empty;
        public int Size => 1;
        public void PostDeserialize(string fileName)
        {

        }
    }
    public class PlayerMoveInfo : DataSet<PlayerMoveData>
    {
        protected PlayerMoveData m_moveData;
        public float NormalMoveSpeed => m_moveData.NormalMoveSpeed;
        public float CombatMoveSpeed => m_moveData.CombatMoveSpeed;
        public BoundRadius BoundRadius => m_moveData.BoundRadius;

        protected override void InitData(ITemplateFile<PlayerMoveData> templateFile)
        {
            m_moveData = templateFile.Templates.ElementAt(0);
        }
    }
}
