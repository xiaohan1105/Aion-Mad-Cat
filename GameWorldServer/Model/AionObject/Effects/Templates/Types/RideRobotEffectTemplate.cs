using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.AttackCalculate;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class RideRobotEffectTemplate : AEffectTemplate
    {
        public RideRobotEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.RideRobot, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.SetReserved3(Order, ActionObserver.CreateUnEquipAction((player, item) =>
            {
                if (item.Template.WeaponType != WeaponType.NoWeapon)
                {
                    effect.EndEffect();
                }
            }));
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)
            {
                var player = (PlayerObject)effect.Effected;
                player.PlayerController.RideRobot();
                player.ObserverController.AddObserver((ActionObserver)effect.GetReserved3(Order));
            }
        }

        public override void EndEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)
            {
                var player = (PlayerObject)effect.Effected;
                player.PlayerController.LeaveRideRobot();
                player.ObserverController.RemoveObserver((ActionObserver)effect.GetReserved3(Order));
            }
        }
    }
}
