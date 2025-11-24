using AiCore;
using AiCore.Templates.Actions;
using AiCore.Templates.Enums;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GamePlayCutsceneByUserIndicator : PlayCutsceneByUserIndicator
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            AiEnv env = objects[1] as AiEnv;
            var target = env.GetUser(Target);
            if (target != null)
            {
                switch (PlayTargetType)
                {
                    case PlayTargetIndicator.CutscenePlayToUser:
                        target.PlayerController.PlayCutscene(CutsceneId);
                        if (TeleportAlias != null && TeleportAlias != "")
                            TeleportService.TeleportToAlias(target, TeleportAlias);
                        break;
                    case PlayTargetIndicator.CutscenePlayToParty:
                        if (target.PlayerParty != null)
                        {
                            foreach (var partyMember in target.PlayerParty.OnlineMembers)
                            {
                                partyMember.Object.PlayerController.PlayCutscene(CutsceneId);
                                if (TeleportAlias != null && TeleportAlias != "")
                                    TeleportService.TeleportToAlias(partyMember.Object, TeleportAlias);
                            }
                        }
                        break;
                    case PlayTargetIndicator.CutscenePlayToAlliance:
                        if (target.InAlliance)
                        {
                            foreach (var partyMember in target.PlayerParty.Alliance.OnlineMembers)
                            {
                                partyMember.Object.PlayerController.PlayCutscene(CutsceneId);
                                if (TeleportAlias != null && TeleportAlias != "")
                                    TeleportService.TeleportToAlias(partyMember.Object, TeleportAlias);
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
