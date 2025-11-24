using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Skills.Enums
{
    public enum SkillSubType : byte
    {
        None = 0,
        Attack,
        Heal,
        MpHeal,
        Buff,
        Debuff,
        Summon,
        SummonTrap,
        SummonHoming,
        Chant
    }
    public static class SkillSubTypeFunctions
    {
        public static StatType GetCastingBoostStatType(this SkillSubType type)
        {
            switch(type)
            {
                case SkillSubType.Attack: return StatType.BoostCastingTimeAttack;
                case SkillSubType.Heal: return StatType.BoostCastingTimeHeal;
                case SkillSubType.MpHeal: return StatType.BoostCastingTimeMpHeal;
                case SkillSubType.Buff: return StatType.BoostCastingTimeBuff;
                case SkillSubType.Debuff: return StatType.BoostCastingTimeDebuff;
                case SkillSubType.Summon: return StatType.BoostCastingTimeSummon;
                case SkillSubType.SummonTrap: return StatType.BoostCastingTimeSummonTrap;
                case SkillSubType.SummonHoming: return StatType.BoostCastingTimeSummonHoming;
                case SkillSubType.Chant: return StatType.BoostCastingTimeChant;
            }
            return StatType.BoostCastingTime;
        }
    }
}
