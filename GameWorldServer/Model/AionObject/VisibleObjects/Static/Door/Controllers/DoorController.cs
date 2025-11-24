using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Static.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Static.Door.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Static.Door.Controllers
{
    public class DoorController : StaticObjectController
    {
        #region Variables
        protected DoorState m_state;
        #endregion
        #region Properties
        public DoorState State => m_state;
        #endregion
        public DoorController() : base(new PlayerAwareNearbyList())
        {
        }
        public void SetState(DoorState state)
        {
            m_state |= state;
        }
        public void UnsetState(DoorState state)
        {
            m_state &= ~state;
        }
        #region Events
        private void OnOpen()
        {
            m_owner.SendPacketNearbyObjects(new SP_Emotion(StaticObject, EmotionType.OpenDoor));
        }
        private void OnClose()
        {
            m_owner.SendPacketNearbyObjects(new SP_Emotion(StaticObject, EmotionType.CloseDoor));
        }
        #endregion
        #region Action
        public void Open()
        {
            m_state &= ~DoorState.Close;
            m_state |= DoorState.Open;
            OnOpen();
        }
        public void Close()
        {
            m_state &= ~DoorState.Open;
            m_state |= DoorState.Close;
            OnClose();
        }
        #endregion
    }
}
