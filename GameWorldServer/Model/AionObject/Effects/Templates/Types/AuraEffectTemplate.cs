using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Helpers;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class AuraEffectTemplate : AEffectTemplate
    {
        string m_skillName;//1
        ushort m_skillId;
        ushort m_distance;//3
        ushort m_distanceZ;//4
        TargetRange m_targetRange;//5
        TargetRelationRestriction m_targetRelationRestriction;//6
        public AuraEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Aura, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            m_skillName = Utility.Normalize(Reserveds[1]);
            m_skillId = (ushort)(DataManager.Instance.SkillTemplates[m_skillName]?.Id ?? 0);
            ushort.TryParse(Reserveds[3], out m_distance);
            ushort.TryParse(Reserveds[4], out m_distanceZ);
            Enum.TryParse(Reserveds[5], true, out m_targetRange);
            Enum.TryParse(Reserveds[6], true, out m_targetRelationRestriction);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            effect.AddPeriodicTask(Order, () =>
            {
                switch (m_targetRange)
                {
                    case TargetRange.OnlyOne:
                        ApplyAura(effect, effect.Effected);
                        break;
                    case TargetRange.Party:
                        if (effect.Effector is PlayerObject)
                        {
                            var party = ((PlayerObject)effect.Effector).PlayerParty;
                            if (party != null)
                            {
                                foreach (var member in party.OnlineMembers)
                                {
                                    ApplyAura(effect, member.Object);
                                }
                            }
                            else
                                ApplyAura(effect, effect.Effector);
                        }
                        break;
                    case TargetRange.Alliance:
                        if (effect.Effector is PlayerObject)
                        {
                            var alliance = ((PlayerObject)effect.Effector).PlayerParty.Alliance;
                            if (alliance != null)
                            {
                                foreach (var member in alliance.OnlineMembers)
                                {
                                    ApplyAura(effect, member.Object);
                                }
                            }
                            else
                                ApplyAura(effect, effect.Effector);
                        }
                        break;
                    case TargetRange.Guild:
                        if (effect.Effector is PlayerObject)
                        {
                            var guild = ((PlayerObject)effect.Effector).Guild;
                            if (guild != null)
                            {
                                foreach (var member in guild.OnlineMembers)
                                {
                                    ApplyAura(effect, member.Player);
                                }
                            }
                            else
                                ApplyAura(effect, effect.Effector);
                        }
                        break;
                    case TargetRange.Area:
                        effect.Effector.NearbyList.DoOnAllCreatures(c => ApplyAura(effect, c));
                        break;
                    case TargetRange.Party_WithPet:
                        if (effect.Effector is PlayerObject)
                        {
                            var alliance = ((PlayerObject)effect.Effector).PlayerParty.Alliance;
                            if (alliance != null)
                            {
                                foreach (var member in alliance.OnlineMembers)
                                {
                                    ApplyAura(effect, member.Object, true);
                                }
                            }
                            else
                                ApplyAura(effect, effect.Effector);
                        }
                        break;
                    case TargetRange.Alliance_WithPet:
                        if (effect.Effector is PlayerObject)
                        {
                            var alliance = ((PlayerObject)effect.Effector).PlayerParty.Alliance;
                            if (alliance != null)
                            {
                                foreach (var member in alliance.OnlineMembers)
                                {
                                    ApplyAura(effect, member.Object, true);
                                }
                            }
                            else
                                ApplyAura(effect, effect.Effector);
                        }
                        break;
                    default:
                        ApplyAura(effect, effect.Effector);
                        break;
                }
                effect.Effector.SendPacketNearbyObjects(new SP_MantraEffect(effect.Effector, m_skillId));
            }, 6500);
            return true;
        }


        public override void StartEffect(SkillEffect effect)
        {
            effect.StartPeriodicTask(Order);
        }

        public override void EndEffect(SkillEffect effect)
        {
            effect.RemovePeriodicTask(Order);
        }

        void ApplyAura(SkillEffect effect, ACreatureObject creature, bool withPet = false)
        {
            //Ki probálni a skill use parancsot TODO
            if (creature == null) return;
            if (GameMathHelper.GetDistance(effect.Effector, creature) > (m_distance + effect.Effector.EffectController.ExtendAuraRange)) return;
            if (MathF.Abs(effect.Effector.WorldPosition.Z - creature.WorldPosition.Z) > (m_distanceZ + effect.Effector.EffectController.ExtendAuraRange)) return;
            switch (m_targetRelationRestriction)
            {
                case TargetRelationRestriction.Friend:
                    if (!effect.Effector.IsFriend(creature)) return;
                    break;
                case TargetRelationRestriction.Enemy:
                    if (!effect.Effector.IsEnemy(creature)) return;
                    break;
                default:
                    break;
            }
            EffectFactory.CreateEffect(m_skillName, effect.Effector, creature, effect.OwnerSkill)?.Initialize()?.ApplyEffect();
            if (withPet && creature is PlayerObject player && player.PlayerController.Summon != null)
                EffectFactory.CreateEffect(m_skillName, effect.Effector, player.PlayerController.Summon, effect.OwnerSkill)?.Initialize()?.ApplyEffect();
        }
    }
}
