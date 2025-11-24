using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Effects;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Effect
{
    public class PlayerEffectController : CreatureEffectController
    {
        public PlayerObject Player => (PlayerObject)m_owner;
        #region Events
        public override void OnStartEffect(SkillEffect effect)
        {
            base.OnStartEffect(effect);
            Player.SendPacket(new SP_AbnormalState(Player));
        }
        public override void OnEndEffect(SkillEffect effect)
        {
            base.OnEndEffect(effect);
            Player.SendPacket(new SP_AbnormalState(Player));
        }
        #endregion
        #region Actions
        public override void AddEffect(SkillEffect newEffect)
        {
            base.AddEffect(newEffect);
        }
        #endregion
    }
}
