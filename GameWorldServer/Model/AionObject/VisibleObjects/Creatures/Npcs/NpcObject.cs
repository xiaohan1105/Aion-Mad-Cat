using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Teams.Party;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats.Containers;
using GameWorldServer.Model.World.Templates.Spawns;
using MathCore;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs
{
    public class NpcObject : ACreatureObject
    {
        #region Variables
        protected PlayerObject m_master;
        protected LocationTemplate m_spawnPoint;
        protected NpcParty m_npcParty;
        protected DropItem[] m_registedDropItems;
        protected DateTime m_respawnDate;
        #endregion
        #region Properties
        public virtual NpcObjectType NpcObjectType => NpcObjectType.Normal;
        public PlayerObject Master => m_master;
        public string WayPathName => m_spawnPoint.WayPointNames?[0] ?? null;
        public virtual string MasterName => m_master?.Name ?? "";
        public ushort EditorId => m_spawnPoint.EditorId;
        public DropItem[] RegistedDropItems => m_registedDropItems;
        public Vector3F SpawnPoint => m_spawnPoint.PositionV;
        public LocationTemplate SpawnLocation => m_spawnPoint;
        public NpcParty Party { get => m_npcParty; set => m_npcParty = value; }
        public DateTime RespawnDate { get => m_respawnDate; set => m_respawnDate = value; }
        public int TemplateId => NpcTemplate.Id;
        public NpcStats NpcStats => (NpcStats)m_creatureStats;
        public NpcTemplate NpcTemplate => (NpcTemplate)m_template;
        public NpcNearbyList NpcNearbyList => (NpcNearbyList)m_controller.NearbyList;
        public NpcController NpcController => (NpcController)m_controller;
        public NpcMoveController NpcMoveController => NpcController.NpcMoveController;
        public NpcAttackController NpcAttackController => NpcController.NpcAttackController;
        public override bool IsFlying => m_spawnPoint is SpawnLocation ? ((SpawnLocation)m_spawnPoint).Territory.AerialSpawn : false;
        public bool HasWalkRoutes => WayPathName != null;
        public bool SupportedMove => MoveController.MovementSpeed > 0;
        #endregion
        public NpcObject(uint objectId, NpcTemplate template, NpcController controller, LocationTemplate spawnPoint, PlayerObject master) : base(objectId, template, controller)
        {
            m_creatureStats = new NpcStats(this);
            m_spawnPoint = spawnPoint;
            m_master = master;
        }
        public void RegisterDrop(List<DropItem> dropItems)
        {
            dropItems.Sort();
            m_registedDropItems = new DropItem[dropItems.Count];
            foreach (var drop in dropItems)
            {
                m_registedDropItems[drop.Index] = drop;
            }
        }
    }
}
