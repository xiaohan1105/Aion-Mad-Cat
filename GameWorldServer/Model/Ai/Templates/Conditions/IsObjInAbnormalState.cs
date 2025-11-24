using AiCore.Templates.Conditions;
using AiCore.Templates.Enums;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.Skills.Enums;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsObjInAbnormalState : IsObjInAbnormalState
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            AAionObject target = env.GetWho(Obj);
            if (target is NpcObject)
            {
                var status = ((NpcObject)target).EffectController.AbnormalStatus;
                switch (AbnormalStatus)
                {
                    case AbnormalStateCondition.AbnStateI_Sancuary:
                        return npcAi.Owner.EffectController.HasSanctuaryState;
                    case AbnormalStateCondition.AbnStateI_MentalGroup:
                        return AbnormalState.MentalGroup.HasFlag(status);
                    case AbnormalStateCondition.AbnStateI_StunLikeGroup:
                        break;//TODO
                    case AbnormalStateCondition.AbnStateI_CannotActGroup:
                        break;//TODO
                    case AbnormalStateCondition.AbnStateI_PhysicalGroup:
                        return AbnormalState.PhysicalGroup.HasFlag(status);
                    default:
                        return status.HasFlag(AbnormalStatus);
                }
            }
            return false;
        }
    }
}
