using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class DispelEffectTemplate : AEffectTemplate
    {
        DispelType m_displeType;//1
        List<object> m_effects;//2
        MagicalElement m_elemental;//10
        bool m_unk13;//13
        bool m_unk14;//14
        public DispelEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Dispel, skillTemplate)
        {

        }

        public override void InitializeEffectTemplate()
        {
            Enum.TryParse(Reserveds[1].Replace("_", ""), true, out m_displeType);
            m_effects = new List<object>();
            int effectId;
            switch (m_displeType)
            {
                case DispelType.EffectId:
                    if (int.TryParse(Reserveds[2], out effectId))
                        m_effects.Add(effectId);
                    if (int.TryParse(Reserveds[3], out effectId))
                        m_effects.Add(effectId);
                    if (int.TryParse(Reserveds[4], out effectId))
                        m_effects.Add(effectId);
                    if (int.TryParse(Reserveds[5], out effectId))
                        m_effects.Add(effectId);
                    if (int.TryParse(Reserveds[6], out effectId))
                        m_effects.Add(effectId);
                    if (int.TryParse(Reserveds[7], out effectId))
                        m_effects.Add(effectId);
                    if (int.TryParse(Reserveds[8], out effectId))
                        m_effects.Add(effectId);
                    if (int.TryParse(Reserveds[9], out effectId))
                        m_effects.Add(effectId);
                    break;
                case DispelType.EffectIdRange:
                    if (int.TryParse(Reserveds[2], out effectId))
                        m_effects.Add(effectId);
                    if (int.TryParse(Reserveds[3], out effectId))
                        m_effects.Add(effectId);
                    break;
                case DispelType.EffectType:
                    EffectType effectType;
                    if(Enum.TryParse(Reserveds[2], true, out effectType))
                        m_effects.Add(effectType);
                    if (Enum.TryParse(Reserveds[3], true, out effectType))
                        m_effects.Add(effectType);
                    if (Enum.TryParse(Reserveds[4], true, out effectType))
                        m_effects.Add(effectType);
                    if (Enum.TryParse(Reserveds[5], true, out effectType))
                        m_effects.Add(effectType);
                    if (Enum.TryParse(Reserveds[6], true, out effectType))
                        m_effects.Add(effectType);
                    if (Enum.TryParse(Reserveds[7], true, out effectType))
                        m_effects.Add(effectType);
                    if (Enum.TryParse(Reserveds[8], true, out effectType))
                        m_effects.Add(effectType);
                    if (Enum.TryParse(Reserveds[9], true, out effectType))
                        m_effects.Add(effectType);
                    break;
                case DispelType.SlotType:
                    SkillTargetSlot targetSlot;
                    if (Enum.TryParse(Reserveds[2], true, out targetSlot))
                        m_effects.Add(targetSlot);
                    if (Enum.TryParse(Reserveds[3], true, out targetSlot))
                        m_effects.Add(targetSlot);
                    if (Enum.TryParse(Reserveds[4], true, out targetSlot))
                        m_effects.Add(targetSlot);
                    if (Enum.TryParse(Reserveds[5], true, out targetSlot))
                        m_effects.Add(targetSlot);
                    if (Enum.TryParse(Reserveds[6], true, out targetSlot))
                        m_effects.Add(targetSlot);
                    if (Enum.TryParse(Reserveds[7], true, out targetSlot))
                        m_effects.Add(targetSlot);
                    if (Enum.TryParse(Reserveds[8], true, out targetSlot))
                        m_effects.Add(targetSlot);
                    if (Enum.TryParse(Reserveds[9], true, out targetSlot))
                        m_effects.Add(targetSlot);
                    break;
            }
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            bool.TryParse(Reserveds[13], out m_unk13);
            bool.TryParse(Reserveds[14], out m_unk14);
            base.InitializeEffectTemplate();
        }

        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            switch (m_displeType)
            {
                case DispelType.EffectId:
                    foreach (int effectId in m_effects)
                    {
                        effect.Effected.EffectController.RemoveEffectId(effectId);
                    }
                    break;
                case DispelType.EffectIdRange:
                    if(m_effects.Count == 2)
                    {
                        for (int i = (int)m_effects[0]; i <= (int)m_effects[1]; i++)
                        {
                            effect.Effected.EffectController.RemoveEffectId(i);
                        }
                    }
                    break;
                case DispelType.EffectType:
                    foreach (EffectType effectType in m_effects)
                    {
                        effect.Effected.EffectController.RemoveType(effectType);
                    }
                    break;
                case DispelType.SlotType:
                    foreach (SkillTargetSlot targetSlot in m_effects)
                    {
                        effect.Effected.EffectController.RemoveTargetSlot(targetSlot);
                    }
                    break;
            }
        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
