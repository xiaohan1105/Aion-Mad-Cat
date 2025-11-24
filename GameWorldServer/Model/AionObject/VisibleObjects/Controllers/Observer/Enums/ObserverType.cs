namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.Enums
{
    public enum ObserverType
    {
        Move,
        Attack,
        Attacked,
        Spelled,
        Damaged,
        NormalAttack,
        PhysicalAttack,
        MagicalAttack,
        SkillAttack,
        NormalAttacked,
        PhysicalAttacked,
        MagicalAttacked,
        SkillAttacked,
        Heal,
        Healed,
        Equip,
        UnEquip,
        SkillUse,
        SkillEnd,
        StartEffect,
        EndEffect,
        Death,
        Despawn,
        Revive,
        DotAttacked,
        ItemUse,
        AbnormalStateSetted,
        SummonRelease,
        JoinedTeam,
        LeavedTeam,
        Equip_UnEquip = Equip | UnEquip
    }
}
