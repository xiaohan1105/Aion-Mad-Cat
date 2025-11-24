using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Templates;
using GameWorldServer.Model.World;

namespace GameWorldServer.Model.AionObject.VisibleObjects
{
    public class VisibleObject : AAionObject
    {
        #region Variables
        public static readonly float VisibilityDistance = 95;
        public static readonly float MaxZvisibleDistance = 95;

        protected WorldPosition m_worldPosition;
        protected IVisibleObjectTemplate m_template;
        protected AVisibleObjectController m_controller;
        #endregion
        #region Properties
        public virtual WorldPosition WorldPosition { get => m_worldPosition; set => m_worldPosition = value; }
        public AVisibleObjectController Controller => m_controller;
        public ObserverController ObserverController => m_controller.ObserverController;
        public VisibleNearbyList NearbyList => m_controller.NearbyList;
        public IVisibleObjectTemplate Template => m_template;
        public VisibleObject Target => m_controller.Target;
        public uint TargetObjId => m_controller.Target?.ObjectId ?? 0;
        public int ModelId => m_template?.ModelId ?? 0;
        public int NameId => m_template?.NameId ?? 0;
        public override string Name => m_template?.Name ?? "";
        #endregion
        protected VisibleObject(uint objectId, IVisibleObjectTemplate template, AVisibleObjectController controller) : base(objectId)
        {
            m_template = template;
            m_controller = controller;
        }
        public virtual void SendPacketNearbyObjects(ServerPacket pkt, bool toSelf = false)
        {
            NearbyList.DoOnAllPlayers((player) => player.SendPacket(pkt));
        }

        public override string ToString()
        {
            return $"ObjectId: {ObjectId} Name: {Name} ModelId: {ModelId} Position: {WorldPosition}";
        }
    }
}
