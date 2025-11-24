using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameAddBattleTimer : AddBattleTimer
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.NpcOwner.NpcController.NpcAttackController.AddBattleTimer(BTimerIndicator, Delay);
        }
    }
}
