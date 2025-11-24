using GameWorldServer.Model.Abyss;
using GameWorldServer.Model.Ai.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Network.Aion.Server;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.Ai.Npc.Abyss
{
    public class ShieldNpcOffAi : ANpcAi
    {
        #region Variables
        protected ANpcAi m_parentAi;
        protected AbyssInfo m_abyssInfo;
        protected SP_AbyssShieldInfos m_shieldInfosPacket;
        #endregion
        #region Properties
        public override AttackIntention AttackIntention => m_parentAi.AttackIntention;
        public AbyssNpcObject AbyssNpc => (AbyssNpcObject)m_owner;
        #endregion
        public ShieldNpcOffAi(ANpcAi parentAi)
        {
            m_parentAi = parentAi;
        }

        internal override void SetOwner([NotNull] ACreatureObject creature)
        {
            base.SetOwner(creature);
            m_abyssInfo = AbyssNpc.AbyssInfo;
            m_shieldInfosPacket = new SP_AbyssShieldInfos(m_abyssInfo);
        }

        public override void DoNextAction()
        {
            m_parentAi.DoNextAction();
        }
        protected override void OnSpawnEvent()
        {
            base.OnSpawnEvent();
            m_abyssInfo.ChangeShield(false);
            SendShieldPacket();
        }
        protected override void OnDespawnEvent()
        {
            base.OnDespawnEvent();
            m_abyssInfo.ChangeShield(true);
            SendShieldPacket();
        }
        protected void SendShieldPacket()
        {
            NpcOwner.WorldPosition.LevelInstance.DoAllPlayer(p => p.SendPacket(m_shieldInfosPacket));
        }
    }
}
