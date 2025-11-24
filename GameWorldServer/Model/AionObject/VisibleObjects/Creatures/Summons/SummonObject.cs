using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Enums;
using GameWorldServer.Model.Stats.Containers;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons
{
    public class SummonObject : ACreatureObject
    {
        #region Variables
        protected PlayerObject m_master;
        protected SummonMode m_mode;
        protected int m_lifeTime;
        #endregion
        #region Properties
        public PlayerObject Master => m_master;
        public NpcObjectType NpcObjectType => NpcObjectType.Summon;
        public SummonMode Mode => m_mode;
        public int LifeTime => m_lifeTime;
        public NpcTemplate NpcTemplate => (NpcTemplate)m_template;
        public SummonController SummonController => (SummonController)m_controller;
        public SummonMoveController SummonMoveController => SummonController.SummonMoveController;
        public SummonAttackController SummonAttackController => SummonController.SummonAttackController;
        #endregion
        public SummonObject(uint objectId, NpcTemplate template, PlayerObject master, int lifeTime) : base(objectId, template, new SummonController())
        {
            m_master = master;
            m_mode = SummonMode.Guard;
            m_lifeTime = lifeTime;
            m_creatureStats = new SummonStats(this);
        }
        public void ChangeMode(SummonMode mode, UnsummonType unsummonType = UnsummonType.None)
        {
            m_mode = mode;
            SummonController.OnChangeMode(mode, unsummonType);
        }
    }
}
