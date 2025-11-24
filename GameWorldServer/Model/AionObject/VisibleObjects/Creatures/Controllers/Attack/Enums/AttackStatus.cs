namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums
{
    public enum AttackStatus
    {
        None = -1,
        Dodge = 0,
        OffHandDodge = 1,
        Parry = 2,
        OffHandParry = 3,
        Block = 4,
        OffHandBlock = 5,
        Resist = 6,
        OffHandResist = 7,
        Buff = 8,
        OffHandBuff = 9,
        NormalHit = 10,
        OffHandNormalHit = 11,
        CriticalDodge = 192,
        CriticalParry = 194,
        CriticalBlock = 196,
        CriticalResist = 198,
        Critical = 202,
        OffHandCriticalDodge = 209,
        OffHandCriticalParry = 211,
        OffHandCriticalBlock = 213,
        OffHandCriticalResist = 215,
        OffHandCritical = 219
    }

    public static class AttackStatusFunctions
    {
        public static AttackStatus GetBaseStatus(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.Dodge:
                case AttackStatus.OffHandDodge:
                case AttackStatus.CriticalDodge:
                case AttackStatus.OffHandCriticalDodge:
                    return AttackStatus.Dodge;
                case AttackStatus.Parry:
                case AttackStatus.OffHandParry:
                case AttackStatus.CriticalParry:
                case AttackStatus.OffHandCriticalParry:
                    return AttackStatus.Parry;
                case AttackStatus.Block:
                case AttackStatus.OffHandBlock:
                case AttackStatus.CriticalBlock:
                case AttackStatus.OffHandCriticalBlock:
                    return AttackStatus.Block;
                case AttackStatus.Resist:
                case AttackStatus.OffHandResist:
                case AttackStatus.CriticalResist:
                case AttackStatus.OffHandCriticalResist:
                    return AttackStatus.Resist;
                case AttackStatus.Buff:
                case AttackStatus.OffHandBuff:
                    return AttackStatus.Buff;
                case AttackStatus.NormalHit:
                case AttackStatus.OffHandNormalHit:
                    return AttackStatus.NormalHit;
                case AttackStatus.Critical:
                case AttackStatus.OffHandCritical:
                    return AttackStatus.Critical;
            }
            return AttackStatus.None;
        }
        public static AttackStatus GetSubHandStatus(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.Dodge:
                    return AttackStatus.OffHandDodge;
                case AttackStatus.CriticalDodge:
                    return AttackStatus.OffHandCriticalDodge;
                case AttackStatus.Parry:
                    return AttackStatus.OffHandParry;
                case AttackStatus.CriticalParry:
                    return AttackStatus.OffHandCriticalParry;
                case AttackStatus.Block:
                    return AttackStatus.OffHandBlock;
                case AttackStatus.CriticalBlock:
                    return AttackStatus.OffHandCriticalBlock;
                case AttackStatus.Resist:
                    return AttackStatus.OffHandResist;
                case AttackStatus.CriticalResist:
                    return AttackStatus.OffHandCriticalResist;
                case AttackStatus.Buff:
                case AttackStatus.OffHandBuff:
                    return AttackStatus.OffHandBuff;
                case AttackStatus.NormalHit:
                    return AttackStatus.OffHandNormalHit;
                case AttackStatus.Critical:
                    return AttackStatus.OffHandCritical;
            }
            return AttackStatus.None;
        }
        public static int GetMask(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.Block:
                case AttackStatus.OffHandBlock:
                case AttackStatus.CriticalBlock:
                case AttackStatus.OffHandCriticalBlock:
                    return 32;
                case AttackStatus.Parry:
                case AttackStatus.OffHandParry:
                case AttackStatus.CriticalParry:
                case AttackStatus.OffHandCriticalParry:
                    return 64;
                case AttackStatus.Dodge:
                case AttackStatus.OffHandDodge:
                case AttackStatus.CriticalDodge:
                case AttackStatus.OffHandCriticalDodge:
                    return 128;
                case AttackStatus.Resist:
                case AttackStatus.OffHandResist:
                case AttackStatus.CriticalResist:
                case AttackStatus.OffHandCriticalResist:
                    return 256;
            }
            return 0;
        }
        public static bool IsDodge(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.Dodge:
                case AttackStatus.OffHandDodge:
                case AttackStatus.CriticalDodge:
                case AttackStatus.OffHandCriticalDodge:
                    return true;
            }
            return false;
        }
        public static bool IsParry(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.Parry:
                case AttackStatus.OffHandParry:
                case AttackStatus.CriticalParry:
                case AttackStatus.OffHandCriticalParry:
                    return true;
            }
            return false;
        }
        public static bool IsBlock(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.Block:
                case AttackStatus.OffHandBlock:
                case AttackStatus.CriticalBlock:
                case AttackStatus.OffHandCriticalBlock:
                    return true;
            }
            return false;
        }
        public static bool IsResist(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.Resist:
                case AttackStatus.OffHandResist:
                case AttackStatus.CriticalResist:
                case AttackStatus.OffHandCriticalResist:
                    return true;
            }
            return false;
        }
        public static bool IsBuff(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.Buff:
                case AttackStatus.OffHandBuff:
                    return true;
            }
            return false;
        }
        public static bool IsNormalHit(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.NormalHit:
                case AttackStatus.OffHandNormalHit:
                    return true;
            }
            return false;
        }
        public static bool IsCritical(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.CriticalDodge:
                case AttackStatus.OffHandCriticalDodge:
                case AttackStatus.CriticalParry:
                case AttackStatus.OffHandCriticalParry:
                case AttackStatus.CriticalBlock:
                case AttackStatus.OffHandCriticalBlock:
                case AttackStatus.CriticalResist:
                case AttackStatus.OffHandCriticalResist:
                case AttackStatus.Critical:
                case AttackStatus.OffHandCritical:
                    return true;
            }
            return false;
        }
        public static bool IsOffHand(this AttackStatus status)
        {
            switch (status)
            {
                case AttackStatus.OffHandDodge:
                case AttackStatus.OffHandParry:
                case AttackStatus.OffHandBlock:
                case AttackStatus.OffHandBuff:
                case AttackStatus.OffHandResist:
                case AttackStatus.OffHandNormalHit:
                case AttackStatus.OffHandCriticalParry:
                case AttackStatus.OffHandCriticalBlock:
                case AttackStatus.OffHandCriticalResist:
                case AttackStatus.OffHandCriticalDodge:
                case AttackStatus.OffHandCritical:
                    return true;
            }
            return false;
        }
    }
}
