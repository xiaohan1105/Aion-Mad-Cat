using AiCore.Enums;
using GameWorldServer.Model.Ai;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services
{
    public sealed class AiWakeUpService
    {
        public static void OnEnterWakeUp(ACreatureAi creatureAi)
        {
            if (creatureAi.IsInState(CreatureAiState.WakeUp)) return;

            creatureAi.SetState(CreatureAiState.WakeUp);
            creatureAi.SetState(CreatureAiState.Idle);

            creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.WakeUp, AiEnv.Default(creatureAi.Owner));
            creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.EnterWakeupState, AiEnv.Default(creatureAi.Owner));
        }
        public static void OnLeaveWakeUp(ACreatureAi creatureAi)
        {
            if (!creatureAi.IsInState(CreatureAiState.WakeUp)) return;

            creatureAi.UnSetState(CreatureAiState.WakeUp);
            creatureAi.UnSetState(CreatureAiState.Idle);

            creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.LeaveWakeupState, AiEnv.Default(creatureAi.Owner));
        }
    }
}
