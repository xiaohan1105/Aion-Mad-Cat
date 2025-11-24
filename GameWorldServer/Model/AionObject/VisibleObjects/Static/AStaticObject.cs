using GameWorldServer.Model.AionObject.VisibleObjects.Static.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Templates;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Static
{
    public abstract class AStaticObject : VisibleObject
    {
        #region Properties
        public abstract int EditorId { get; }
        public abstract short State { get; }
        #endregion
        protected AStaticObject(uint objectId, IVisibleObjectTemplate template, StaticObjectController controller) : base(objectId, template, controller)
        {
        }
    }
}
