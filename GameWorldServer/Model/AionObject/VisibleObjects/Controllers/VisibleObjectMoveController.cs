using MathCore;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers
{
    public class VisibleObjectMoveController
    {
        #region Variables
        protected VisibleObject m_owner;
        protected byte m_heading;
        protected Vector3F m_targetDest;
        protected Vector3F m_vehicle;
        protected int m_vehicleSpeed;
        protected Vector3F m_vector;
        protected byte m_glideFlag;
        #endregion
        #region Properties
        public VisibleObject Owner => m_owner;
        public Vector3F Vector { get => m_vector; set => m_vector = value; }
        public Vector3F Vehicle { get => m_vehicle; set => m_vehicle = value; }
        public byte Heading => m_heading;
        public byte GlideFlag { get => m_glideFlag; set => m_glideFlag = value; }
        public virtual Vector3F TargetDest => m_targetDest;
        #endregion

        internal virtual void SetOwner([NotNull] VisibleObject visibleObject)
        {
            if (m_owner == null)
            {
                m_owner = visibleObject;
            }
        }
        public virtual void MoveToDestination() { }
        public virtual void SetNewDirection(Vector3F pos2)
        {
            m_targetDest = pos2;
        }
        public virtual void SetNewDirection(Vector3F pos, byte heading)
        {
            m_heading = heading;
            SetNewDirection(pos);
        }
        public virtual void StartMovingToDestination()
        {

        }
    }
}
