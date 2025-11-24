using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public abstract class AItemAction
    {
        public virtual bool EndCastOnly => false;
        public virtual short StartCastAnimation => 0;
        public virtual short EndCastAnimation => 1;
        public virtual short CancelCastAnimation => 2;
        public virtual int CastingDelay => -1;

        public abstract bool CanAction(ItemUseEnv itemUseEnv);
        public virtual void SetStartAnimation(ItemUseEnv itemUseEnv)
        {
            itemUseEnv.CastAnimationId = StartCastAnimation;
        }
        public virtual void SetCancelAnimation(ItemUseEnv itemUseEnv)
        {
            itemUseEnv.CastAnimationId = CancelCastAnimation;
        }
        public virtual void SetEndAnimation(ItemUseEnv itemUseEnv)
        {
            itemUseEnv.CastAnimationId = EndCastAnimation;
        }

        public abstract void Action(ItemUseEnv itemUseEnv);
        public virtual void CancelAction(ItemUseEnv itemUseEnv)
        {
            
        }
    }
}
