using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class DPTransferEffectTemplate : AEffectTemplate
    {
        public DPTransferEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.DPTransfer, skillTemplate)
        {

        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            if (effect.Effector is PlayerObject player1 && effect.Effected is PlayerObject player2)
            {
                player1.PlayerStats.IncreaseDamagePoint(player2.PlayerStats.DamagePoint);
                player2.PlayerStats.SetDamagePoint(0);
            }
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
