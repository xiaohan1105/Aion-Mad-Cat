using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class HealEffectTemplate : AEffectTemplate
    {
        bool _percent;//6
        ushort _delta;//8
        ushort _value;//9
        public HealEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Heal, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            if (Reserveds[6] == "1") _percent = true;
            ushort.TryParse(Reserveds[8], out _delta);
            ushort.TryParse(Reserveds[9], out _value);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.AttackStatus = AttackStatus.NormalHit;
            int resultValue = _value + _delta * effect.SkillLevel;
            int maxHp = effect.Effected.CreatureStats.MaxHealthPoint.Value;
            if (_percent)
                resultValue = (int)(maxHp * resultValue / 100f);

            int boostHealAdd = effect.Effector.CreatureStats.HealSkillBoost.Value;
            int boostHeal = effect.Effector.CreatureStats.GetStat(StatType.HealSkillBoost, resultValue).Value;
            if (boostHealAdd > 0)
            {
                resultValue = (int)(boostHeal + boostHeal * boostHealAdd / 1000f);
            }
            effect.SetReserved1(Order, effect.Effector.CreatureStats.GetStat(StatType.HealSkillBoost, resultValue).Value);

            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (CheckTime > 0) effect.SetReserved2(Order, ThreadPoolManager.Schedule($"{effect.Effector.ObjectId}_{effect.Effected.ObjectId}_{effect.SkillId}_HealEffectTemplate", () => effect.Effected.CreatureStats.IncreaseHealthPoint(StatAction.NaturalHp, (int)effect.GetReserved1(Order), effect.SkillId, EffectType.CancelCasting), CheckTime, CheckTime));
        }
        public override void EndEffect(SkillEffect effect)
        {
            if (effect.GetReserved2(Order) != null) ((SimpleTask)effect.GetReserved2(Order)).Deactivate();
        }
    }
}
