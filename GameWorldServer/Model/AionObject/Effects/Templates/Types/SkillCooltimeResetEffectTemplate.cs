using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.AionObject.Effects.Enums;
using System;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class SkillCooltimeResetEffectTemplate : AEffectTemplate
    {
        SkillCooltimeResetType m_type;//1
        ushort m_id2;//2
        ushort m_id3;//3
        ushort m_id4;//4
        ushort m_id5;//5
        ushort m_id6;//6
        ushort m_id7;//7
        ushort m_id8;//8
        public SkillCooltimeResetEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.SkillCooltimeReset, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            if (!Enum.TryParse(Reserveds[1].Replace("_", ""), true, out m_type))
                m_type = SkillCooltimeResetType.None;
            ushort.TryParse(Reserveds[2], out m_id2);
            ushort.TryParse(Reserveds[3], out m_id3);
            ushort.TryParse(Reserveds[4], out m_id4);
            ushort.TryParse(Reserveds[5], out m_id5);
            ushort.TryParse(Reserveds[6], out m_id6);
            ushort.TryParse(Reserveds[7], out m_id7);
            ushort.TryParse(Reserveds[8], out m_id8);
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {
            if (effect.Effected is PlayerObject)
            {
                var effected = ((PlayerObject)effect.Effected);
                switch (m_type)
                {
                    case SkillCooltimeResetType.DelayId:
                        if (m_id2 != 0) effected.SkillList.SetNullDelay(m_id2);
                        if (m_id3 != 0) effected.SkillList.SetNullDelay(m_id3);
                        if (m_id4 != 0) effected.SkillList.SetNullDelay(m_id4);
                        if (m_id5 != 0) effected.SkillList.SetNullDelay(m_id5);
                        if (m_id6 != 0) effected.SkillList.SetNullDelay(m_id6);
                        if (m_id7 != 0) effected.SkillList.SetNullDelay(m_id7);
                        if (m_id8 != 0) effected.SkillList.SetNullDelay(m_id8);
                        break;
                    case SkillCooltimeResetType.DelayIdRange:
                        for (ushort i = m_id2; i <= m_id3; i++)
                        {
                            effected.SkillList.SetNullDelay(i);
                        }
                        break;
                    default:
                        break;
                }
                effected.PlayerController.OnRemovedSkillCooltimes();
                effected.SkillList.RemoveNullDelay();
            }
        }

        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
