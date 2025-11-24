using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.Skills.Enums;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model
{
    public class AttackResult
    {
        public int Damage { get; set; }
        public AttackStatus AttackStatus { get; set; }
        public HitType HitType { get; set; }
        public ShieldType ShieldType { get; set; }
        public int ShieldDamage { get; set; }
        public ushort ShieldSkillId { get; set; }
        public int ReflectedDamage { get; set; }
        public ushort ReflectedSkillId { get; set; }
        public ACreatureObject ShieldEffector { get; set; }
        public AttackResult(int damage, AttackStatus attackStatus)
        {
            Damage = damage;
            AttackStatus = attackStatus;
        }

        public AttackResult(int damage, AttackStatus attackStatus, HitType type = HitType.EveryHit) : this(damage, attackStatus)
        {
            HitType = type;
        }
    }
}
