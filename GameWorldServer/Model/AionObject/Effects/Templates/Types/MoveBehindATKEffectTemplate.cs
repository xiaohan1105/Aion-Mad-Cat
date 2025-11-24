using Common.Helpers;
using Common.Utilities;
using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.World.Services;
using MathCore;
using MathCore.Bounding.Collison;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class MoveBehindATKEffectTemplate : AEffectTemplate
    {
        ushort _percDelta;//1
        ushort _perValue;//2
        ushort _delta;//3
        ushort _value;//4
        byte _prob1;//5 ?
        byte _prob2;//6 ?
        bool m_unk7;
        byte m_randomDamageType;//8 
        bool _unk11;//11
        ushort m_bonusDamageDelta;//20 
        ushort m_bonusDamageValue;//21
        DamageRaceType[] m_bonusDamageCondition;//22 _dmg_race_type_A-D formok amik megnövelik a damaget mint pl az assa form TODO form bonus _nFlying Abnormal stat is lehet
        public MoveBehindATKEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.MoveBehindATK, skillTemplate)
        {
        }
        public override void InitializeEffectTemplate()
        {
            ushort.TryParse(Reserveds[1], out _percDelta);
            ushort.TryParse(Reserveds[2], out _perValue);
            ushort.TryParse(Reserveds[3], out _delta);
            ushort.TryParse(Reserveds[4], out _value);

            byte.TryParse(Reserveds[5], out _prob1);
            if (!byte.TryParse(Reserveds[6], out _prob2)) _prob2 = 100;

            bool.TryParse(Reserveds[7], out m_unk7);

            byte.TryParse(Reserveds[8], out m_randomDamageType);

            bool.TryParse(Reserveds[11], out _unk11);

            ushort.TryParse(Reserveds[20], out m_bonusDamageDelta);
            ushort.TryParse(Reserveds[21], out m_bonusDamageValue);

            if (Reserveds[22] != null)
            {
                string[] splitter = Reserveds[22].Trim().Split(' ');
                m_bonusDamageCondition = new DamageRaceType[splitter.Length];
                for (int i = 0; i < splitter.Length; i++)
                {
                    if (!Enum.TryParse(splitter[i].Replace("_", ""), true, out m_bonusDamageCondition[i])) m_bonusDamageCondition[i] = DamageRaceType.None;
                }
            }
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            if (_prob2 == 0 || Utility.ProbabilityInterval(_prob1, _prob2))
            {
                effect.EffectMoveType = EffectMoveType.MoveBehind;
                effect.DashState = DashState.MoveBehind;

                var rad = MathHelper.DegreeToRadian(GameMathHelper.HeadingToDegree(effect.Effected.WorldPosition.Heading));

                var x1 = MathF.Cos(MathF.PI + rad) * 1.3f;
                var y1 = MathF.Sin(MathF.PI + rad) * 1.3f;

                var newLoc = new Vector3F(effect.Effected.WorldPosition.X + x1, effect.Effected.WorldPosition.Y + y1, effect.Effected.WorldPosition.Z);

                var coll = WorldService.Instance.Collisions(effect.Effector, newLoc, false, CollisionIntention.All);

                effect.TargetLocation = coll.ClosestCollision?.ContactPoint ?? newLoc;
                effect.TargetHeading = effect.Effected.WorldPosition.Heading;

                effect.Effector.MoveController.StopMove();

                #region Damage
                int damage = _value + _delta * effect.SkillLevel;
                int percDamage = _perValue + _percDelta * effect.SkillLevel;
                int bonusDamage = m_bonusDamageValue + m_bonusDamageDelta * effect.SkillLevel;
                int accMod = AccMod2 + AccMod1 * effect.SkillLevel;
                int critAddDmb = CriticalAddDmgProbMod2 + CriticalAddDmgProbMod1 * effect.SkillLevel;
                AttackUtils.CalculateSkillResult(ref effect, damage, percDamage, bonusDamage, m_randomDamageType, accMod, CriticalProbMod2, critAddDmb, MagicalElement.None);
                #endregion
                return true;
            }
            return false;
        }
        public override void ApplyEffect(SkillEffect effect)
        {
            effect.Effector.Controller.ChangeTarget(effect.Effected);
            WorldService.Instance.UpdatePosition(effect.Effector, effect.TargetLocation, effect.TargetHeading);
            effect.Effected.AttackController.OnAttacked(effect.Effector, effect.SkillId, effect.Value, effect.SkillTemplate.Type);
            effect.SubEffect?.ApplyEffect();
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}