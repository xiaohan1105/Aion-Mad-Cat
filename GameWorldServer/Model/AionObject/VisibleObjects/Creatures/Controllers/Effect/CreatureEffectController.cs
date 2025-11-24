using AiCore.Enums;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates.Types;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Effects
{
    public class CreatureEffectController
    {
        #region Variables
        private readonly object padlock = new object();

        protected ACreatureObject m_owner;
        protected AbnormalState m_abnormalState;

        protected ConcurrentDictionary<string, SkillEffect> m_passivEffects;
        protected ConcurrentDictionary<string, SkillEffect> m_noshowEffects;
        protected ConcurrentDictionary<string, SkillEffect> m_abnormalEffects;

        protected short m_sanctuaryStates = 0;
        protected short m_extendAuraRange = 0;
        #endregion
        #region Properties
        public AbnormalState AbnormalStatus => m_abnormalState;
        public ICollection<SkillEffect> AbnormalEffects => m_abnormalEffects.Values;
        public bool HasSanctuaryState => m_sanctuaryStates > 0;
        public bool HasPhysicalState => AbnormalState.PhysicalGroup.HasFlag(m_abnormalState);
        public short ExtendAuraRange { get => m_extendAuraRange; set => m_extendAuraRange = value; }
        #endregion
        public CreatureEffectController()
        {
            m_passivEffects = new ConcurrentDictionary<string, SkillEffect>();
            m_noshowEffects = new ConcurrentDictionary<string, SkillEffect>();
            m_abnormalEffects = new ConcurrentDictionary<string, SkillEffect>();
        }
        internal void SetOwner([NotNull] ACreatureObject creature)
        {
            if (m_owner == null) m_owner = creature;
        }
        #region Events
        public virtual void OnStartEffect(SkillEffect effect)
        {
            if (!effect.IsPassive) OnUpdateEffect();

            if (effect.Sanctuary)
                m_sanctuaryStates++;

            m_owner.ObserverController.NotifyStartEffectObservers(effect);
        }
        public virtual void OnUpdateEffect()
        {
            m_owner.SendPacketNearbyObjects(new SP_AbnormalEffects(m_owner));
        }

        public virtual SkillEffect GetEffect(string skillGroupName)
        {
            if (m_abnormalEffects.ContainsKey(skillGroupName)) return m_abnormalEffects[skillGroupName];
            if (m_passivEffects.ContainsKey(skillGroupName)) return m_passivEffects[skillGroupName];
            if (m_noshowEffects.ContainsKey(skillGroupName)) return m_noshowEffects[skillGroupName];
            return null;
        }

        public virtual void OnEndEffect(SkillEffect effect)
        {
            if (!effect.IsPassive) OnUpdateEffect();

            if (effect.Sanctuary)
                m_sanctuaryStates--;

            m_owner.ObserverController.NotifyEndEffectObservers(effect);
        }
        #endregion
        #region Actions
        public virtual void AddEffect(SkillEffect newEffect)
        {
            var effectsToUpdate = GetEffects(newEffect);
            lock(padlock)
            {
                if (effectsToUpdate != null)
                {
                    if (newEffect.IsPassive)
                    {
                        if (m_passivEffects.ContainsKey(newEffect.SkillGroupName))
                        {
                            var existEffect = m_passivEffects[newEffect.SkillGroupName];
                            if (existEffect.SkillChainCategoryLevel > newEffect.SkillChainCategoryLevel || existEffect.SkillChainCategoryLevel == newEffect.SkillChainCategoryLevel)
                            {
                                return;
                            }

                            existEffect.EndEffect();
                        }
                        else
                        {
                            foreach (var passivEffect in m_passivEffects)
                            {
                                if (passivEffect.Value.SkillTemplate.TargetSlot == newEffect.SkillTemplate.TargetSlot)
                                {
                                    foreach (var effectTemplate1 in passivEffect.Value.SkillTemplate.Effects)
                                    {
                                        if (effectTemplate1.EffectId == 0) continue;
                                        foreach (var effectTemplate2 in newEffect.SkillTemplate.Effects)
                                        {
                                            if (effectTemplate2.EffectId == 0) continue;
                                            if (effectTemplate1.EffectId == effectTemplate2.EffectId)
                                            {
                                                if (effectTemplate1.BasicLv > effectTemplate2.BasicLv) return;
                                                passivEffect.Value.EndEffect();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    FindConflictedEffect(effectsToUpdate, newEffect)?.EndEffect();

                    if (!newEffect.IsPassive)
                    {
                        if (SearchConflict(newEffect))
                        {
                            OnUpdateEffect();
                            return;
                        }
                        CheckEffectDelayId(newEffect);
                    }

                    if (effectsToUpdate.ContainsKey(newEffect.SkillGroupName))
                    {
                        var effect = effectsToUpdate[newEffect.SkillGroupName];
                        if (effect.SkillChainCategoryLevel > newEffect.SkillChainCategoryLevel)
                            return;
                        if (effect.SkillChainCategoryLevel == newEffect.SkillChainCategoryLevel && effect.SkillLevel > newEffect.SkillLevel)
                            return;

                        effect.EndEffect();
                    }

                    if (newEffect.Signet != 0)
                    {
                        var signets = effectsToUpdate.Where(k => k.Value.Signet != 0);
                        foreach (var item in signets)
                        {
                            if (item.Value.Signet > newEffect.Signet) 
                                return; 
                            else if (item.Value.Signet == newEffect.Signet)
                            {
                                if (item.Value.SignetLevel > newEffect.SignetLevel) 
                                    return; 
                                else item.Value.EndEffect(); 
                            }
                            else item.Value.EndEffect();
                        }
                    }

                    effectsToUpdate.TryAdd(newEffect.SkillGroupName, newEffect);
                }
            }
            newEffect.StartEffect();
        }

        private SkillEffect FindConflictedEffect(ConcurrentDictionary<string, SkillEffect> effectsToUpdate, SkillEffect newEffect)
        {
            if (newEffect.SkillTemplate.ConflictId == 0) return null;
            foreach (var effect in effectsToUpdate)
            {
                if (effect.Value.SkillTemplate.ConflictId == newEffect.SkillTemplate.ConflictId)
                {
                    return effect.Value;
                }
            }
            return null;
        }

        private bool SearchConflict(SkillEffect newEffect)
        {
            //TODO stigma priority
            if(GetEffects(newEffect).ContainsKey(newEffect.SkillGroupName))
            {
                var effect = GetEffects(newEffect)[newEffect.SkillGroupName];
                if(effect.SkillTemplate.DispelCategory == DispelCategory.Extra && newEffect.SkillTemplate.DispelCategory == DispelCategory.Extra)
                {
                    effect.EndEffect();
                    return false;
                }
            }

            foreach (var effect in m_abnormalEffects)
            {
                if(effect.Value.SkillTemplate.SubType == newEffect.SkillTemplate.SubType || effect.Value.SkillTemplate.TargetSlot == newEffect.SkillTemplate.TargetSlot)
                {
                    foreach (var et in effect.Value.SkillTemplate.Effects)
                    {
                        if (et.EffectId == 0) continue;
                        foreach (var et2 in newEffect.SkillTemplate.Effects)
                        {
                            if (et2.EffectId == 0) continue;
                            if(et.EffectId == et2.EffectId)
                            {
                                if(et.BasicLv > et2.BasicLv)
                                {
                                    if (newEffect.SkillTemplate.TargetSlot != SkillTargetSlot.Debuff)
                                        newEffect.EffectResultStatus = EffectResultStatus.Conflict;
                                    return true;
                                }
                                else
                                {
                                    effect.Value.EndEffect();
                                }
                            }
                        }
                    }
                }
            }

            return false;
        }
            
        private void CheckEffectDelayId(SkillEffect newEffect)
        {
            //TODO
        }
        public void RemoveEffect(string skillGroup)
        {
            SkillEffect skillEffect;
            m_abnormalEffects.TryRemove(skillGroup, out skillEffect);
            skillEffect?.EndEffect();
            m_noshowEffects.TryRemove(skillGroup, out skillEffect);
            skillEffect?.EndEffect();
            m_passivEffects.TryRemove(skillGroup, out skillEffect);
            skillEffect?.EndEffect();
        }
        public void RemoveEffect(int skillId)
        {
            foreach (var effect in m_abnormalEffects)
            {
                if (effect.Value.SkillId == skillId) effect.Value.EndEffect();
            }
            foreach (var effect in m_noshowEffects)
            {
                if (effect.Value.SkillId == skillId) effect.Value.EndEffect();
            }
            foreach (var effect in m_passivEffects)
            {
                if (effect.Value.SkillId == skillId) effect.Value.EndEffect();
            }
        }
        public void RemoveEffectId(int effectId)
        {
            foreach (var effect in m_abnormalEffects)
            {
                if (effect.Value.SkillTemplate.Effects.Exists(e => e.EffectId == effectId)) effect.Value.EndEffect();
            }
            foreach (var effect in m_noshowEffects)
            {
                if (effect.Value.SkillTemplate.Effects.Exists(e => e.EffectId == effectId)) effect.Value.EndEffect();
            }
            foreach (var effect in m_passivEffects)
            {
                if (effect.Value.SkillTemplate.Effects.Exists(e => e.EffectId == effectId)) effect.Value.EndEffect();
            }
        }
        public void RemoveTargetSlot(SkillTargetSlot targetSlot)
        {
            foreach (var effect in m_abnormalEffects)
            {
                if (effect.Value.SkillTemplate.TargetSlot == targetSlot) effect.Value.EndEffect();
            }
            foreach (var effect in m_noshowEffects)
            {
                if (effect.Value.SkillTemplate.TargetSlot == targetSlot) effect.Value.EndEffect();
            }
            foreach (var effect in m_passivEffects)
            {
                if (effect.Value.SkillTemplate.TargetSlot == targetSlot) effect.Value.EndEffect();
            }
        }
        public void RemoveDispelCategory(DispelCategory dispelCategory, SkillTargetSlot targetSlot, int level = int.MaxValue, int count = int.MaxValue, int cancelRate = int.MaxValue)
        {
            foreach (var effect in m_abnormalEffects)
            {
                if (count <= 0) return;
                if (effect.Value.SkillTemplate.DispelCategory == dispelCategory && effect.Value.SkillTemplate.TargetSlot == targetSlot && effect.Value.SkillTemplate.RequiredDispelLevel <= level && effect.Value.SkillTemplate.CancelRate <= cancelRate)
                {
                    effect.Value.EndEffect();
                    count--;
                }
            }
        }
        public void RemoveType(EffectType effectType, bool removeSkillEffect = false)
        {
            foreach (var effect in m_abnormalEffects)
            {
                if (effect.Value.SkillTemplate.Effects.Exists(e => e.EffectType == effectType))
                { 
                    effect.Value.EndEffect();
                    if (removeSkillEffect) m_abnormalEffects.Remove(effect.Key, out _);
                }
            }
            foreach (var effect in m_noshowEffects)
            {
                if (effect.Value.SkillTemplate.Effects.Exists(e => e.EffectType == effectType))
                {
                    effect.Value.EndEffect();
                    if (removeSkillEffect) m_abnormalEffects.Remove(effect.Key, out _);
                }
            }
            foreach (var effect in m_passivEffects)
            {
                if (effect.Value.SkillTemplate.Effects.Exists(e => e.EffectType == effectType))
                {
                    effect.Value.EndEffect();
                    if (removeSkillEffect) m_abnormalEffects.Remove(effect.Key, out _);
                }
            }
        }
        public void RemoveAllEffect()
        {
            foreach (var effect in m_abnormalEffects)
            {
                effect.Value.EndEffect();
            }
            foreach (var effect in m_noshowEffects)
            {
                effect.Value.EndEffect();
            }
            foreach (var effect in m_passivEffects)
            {
                effect.Value.EndEffect();
            }
            m_abnormalEffects.Clear();
            m_noshowEffects.Clear();
            m_passivEffects.Clear();
        }

        public void RemoveEffect(SkillEffect effect)
        {
            GetEffects(effect).Remove(effect.SkillGroupName, out _);
        }
        public bool ContainsEffect(string skillGroup)
        {
            return m_abnormalEffects.ContainsKey(skillGroup) || m_noshowEffects.ContainsKey(skillGroup) || m_passivEffects.ContainsKey(skillGroup);
        }
        private ConcurrentDictionary<string, SkillEffect> GetEffects(SkillEffect effect)
        {
            if (effect.IsPassive)
                return m_passivEffects;
            if (effect.IsToggle && effect.SkillTemplate.TargetSlot == SkillTargetSlot.NoShow)
                return m_noshowEffects;
            return effect.SkillTemplate.TargetSlot == SkillTargetSlot.None ? null : m_abnormalEffects;
        }

        public bool IsAbnormalState(AbnormalState state)
        {
            return m_abnormalState.HasFlag(state);
        }
        public void SetAbnormalState(AbnormalState state)
        {
            m_abnormalState |= state;
            m_owner.ObserverController.NotifyAbnormalStatusSettedObservers(state);
            m_owner.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.EnterAbnormalState, AiEnv.OnEnterAbnormalStateEvent(m_owner, state));
        }
        public void UnSetAbnormalState(AbnormalState state)
        {
            short count = 0;
            foreach (var effect in m_abnormalEffects)
            {
                if (effect.Value.AbnormalState.HasFlag(state)) count++;
            }
            if (count <= 1)
            {
                m_abnormalState &= ~state;
                m_owner.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.LeaveAbnormalState, AiEnv.OnLeaveAbnormalStateEvent(m_owner, state));
            }
        }
        public int GetResistBoost(SkillSubType subType)//TODO Optimalization
        {
            int value = 0;

            foreach (var effect in m_passivEffects)
            {
                var temps = effect.Value.SuccessEffects.Where(e => e.EffectType == EffectType.SubTypeBoostResist && ((SubTypeBoostResistEffectTemplate)e).SubType == subType);
                foreach (var temp in temps)
                {
                    value += (int)effect.Value.GetReserved1(temp.Order);
                }
            }

            foreach (var effect in m_abnormalEffects)
            {
                var temps = effect.Value.SuccessEffects.Where(e => e.EffectType == EffectType.SubTypeBoostResist && ((SubTypeBoostResistEffectTemplate)e).SubType == subType);
                foreach (var temp in temps)
                {
                    value += (int)effect.Value.GetReserved1(temp.Order);
                }
            }

            foreach (var effect in m_noshowEffects)
            {
                var temps = effect.Value.SuccessEffects.Where(e => e.EffectType == EffectType.SubTypeBoostResist && ((SubTypeBoostResistEffectTemplate)e).SubType == subType);
                foreach (var temp in temps)
                {
                    value += (int)effect.Value.GetReserved1(temp.Order);
                }
            }

            return value;
        }
        #endregion
    }
}
