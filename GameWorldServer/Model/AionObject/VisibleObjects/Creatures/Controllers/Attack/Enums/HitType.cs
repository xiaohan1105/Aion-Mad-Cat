namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums
{
    public enum HitType
    {
        PhHit,
        MaHit,
        NmlAtk,
        Skill,
        BackAtk,
        EveryHit,
        NormalHit = NmlAtk,
        MagicalHit = MaHit,
        PhysicalHit = PhHit,
        SkillHit = Skill,
        BackHit = BackAtk
    }
}
