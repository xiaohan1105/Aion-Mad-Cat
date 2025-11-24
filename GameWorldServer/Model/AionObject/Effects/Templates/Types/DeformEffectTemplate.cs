using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Enums;
using System;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class DeformEffectTemplate : AEffectTemplate
    {
        bool m_unk3;//3 default true;
        int m_panelId;//4
        bool m_unk5;//5 default true
        bool m_unk6;//6 default true
        bool m_moveable;//7 default false
        TransformType m_transformType;//8 default none
        string m_modelName;//9
        MagicalElement m_elemental;//10
        WeaponType m_weaponType;//14 default noweapon
        bool m_unk15;//15 default false
        byte m_unk16;//16
        OutfitTransform m_outfitTransform;//18
        public DeformEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.Polymorph, skillTemplate)
        {

        }
        public override void InitializeEffectTemplate()
        {
            bool.TryParse(Reserveds[3], out m_unk3);
            int.TryParse(Reserveds[4], out m_panelId);
            bool.TryParse(Reserveds[5], out m_unk5);
            bool.TryParse(Reserveds[6], out m_unk6);
            bool.TryParse(Reserveds[7], out m_moveable);
            if (!Enum.TryParse(Reserveds[8], true, out m_transformType))
                m_transformType = TransformType.None;
            m_modelName = Utility.Normalize(Reserveds[9]);
            Enum.TryParse(Reserveds[10], true, out m_elemental);
            if (!Enum.TryParse(Reserveds[14], true, out m_weaponType))
                m_weaponType = WeaponType.NoWeapon;
            bool.TryParse(Reserveds[15], out m_unk15);
            byte.TryParse(Reserveds[16], out m_unk16);
            if (!Enum.TryParse(Reserveds[18], true, out m_outfitTransform))
                m_outfitTransform = OutfitTransform.None;
            base.InitializeEffectTemplate();
        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return CalculateImmuniteEffect(effect, StatType.ArDeform, m_elemental);
        }
        public override void StartEffect(SkillEffect effect)
        {
            effect.Effected.TransformController.Transform(m_modelName, m_transformType, effect.SkillId, m_panelId, m_moveable, m_weaponType, m_outfitTransform);
        }
        public override void EndEffect(SkillEffect effect)
        {
            effect.Effected.TransformController.Deform();
        }
    }
}
