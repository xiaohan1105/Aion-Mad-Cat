using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Model.AionObject.Effects.Templates.Types
{
    class StatreformEffectTemplate : AEffectTemplate
    {
        int m_unk1;//1 value:1-4; 1-> Fire, 2 -> Water, 3 -> Earth, 4 -> Air
        int m_unk2;//2 value:10
        MagicalElement m_elemental;//10
        int m_unk12;//12 value:100
        public StatreformEffectTemplate(SkillTemplate skillTemplate) : base(EffectType.StatReform, skillTemplate)
        {

        }
        public override bool CalculateEffect(SkillEffect effect)
        {
            return true;
        }
        public override void StartEffect(SkillEffect effect)
        {

        }
        public override void EndEffect(SkillEffect effect)
        {

        }
    }
}
