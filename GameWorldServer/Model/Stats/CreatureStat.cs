using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Stats
{
    public struct CreatureStat
    {
        public readonly ACreatureObject Owner;
        public readonly StatType StatName;
        public int Bonus;
        public int BonusRate;
        public int Base;
        public int Value => Base + BonusWithRate;
        public int BonusWithRate => (int)(Bonus * (BonusRate / 100f));
        public CreatureStat(ACreatureObject owner, StatType statName, int @base, int bonusRate)
        {
            Owner = owner;
            StatName = statName;
            Base = @base;
            Bonus = 0;
            BonusRate = bonusRate;
        }
        public static CreatureStat Add(CreatureStat left, CreatureStat right)
        {
            var result = new CreatureStat(left.Owner, left.StatName, left.Base + right.Base, 100);
            result.Bonus = left.BonusWithRate + right.BonusWithRate;
            return result;
        }
        public static CreatureStat Subtract(CreatureStat left, CreatureStat right)
        {
            var result = new CreatureStat(left.Owner, left.StatName, left.Base - right.Base, 100);
            result.Bonus = left.BonusWithRate - right.BonusWithRate;
            return result;
        }

        public static CreatureStat operator +(CreatureStat left, CreatureStat right)
        {
            return Add(left, right);
        }
        public static CreatureStat operator -(CreatureStat left, CreatureStat right)
        {
            return Subtract(left, right);
        }
        public static bool operator >(CreatureStat left, CreatureStat right)
        {
            return left.Value > right.Value;
        }
        public static bool operator <(CreatureStat left, CreatureStat right)
        {
            return left.Value < right.Value;
        }
        public static bool operator >=(CreatureStat left, CreatureStat right)
        {
            return left.Value >= right.Value;
        }
        public static bool operator <=(CreatureStat left, CreatureStat right)
        {
            return left.Value <= right.Value;
        }
    }
}
