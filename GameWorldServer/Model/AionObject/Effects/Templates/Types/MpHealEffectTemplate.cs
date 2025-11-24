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
    class MpHealEffectTemplate : AEffectTemplate
    {
        bool m_percent;//6
        ushort m_delta;//8
        ushort m_value;//9
        public MpHealEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.MpHeal, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            if (Reserveds[6] == "1") m_percent = true;
            ushort.TryParse(Reserveds[8], out m_delta);
            ushort.TryParse(Reserveds[9], out m_value);
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.AttackStatus = AttackStatus.NormalHit;
            int resultValue = m_value + m_delta * effect.SkillLevel;
            int maxMp = effect.Effected.CreatureStats.MaxManaPoint.Value;
            if (m_percent)
                resultValue = (int)(maxMp * resultValue / 100f);

            int boostHealAdd = effect.Effector.CreatureStats.HealSkillBoost.Value;
            int boostHeal = effect.Effector.CreatureStats.GetStat(StatType.MpHealSkillBoost, resultValue).Value;
            if (boostHealAdd > 0)
            {
                resultValue = (int)(boostHeal + boostHeal * boostHealAdd / 1000f);
            }
            effect.SetReserved1(Order, effect.Effector.CreatureStats.GetStat(StatType.MpHealSkillBoost, resultValue).Value);
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (CheckTime > 0) effect.SetReserved2(Order, ThreadPoolManager.Schedule($"{effect.Effector.ObjectId}_{effect.Effected.ObjectId}_{effect.SkillId}_MpHealEffectTemplate", () => effect.Effected.CreatureStats.IncreaseManaPoint(StatAction.HealMp, (int)effect.GetReserved1(Order), effect.SkillId, EffectType.Utility), CheckTime, CheckTime));
        }
        public override void EndEffect(SkillEffect effect)
        {
            if (effect.GetReserved2(Order) != null) ((SimpleTask)effect.GetReserved2(Order)).Deactivate();
        }
    }
}
