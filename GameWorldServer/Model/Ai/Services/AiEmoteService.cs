using AiCore.Enums;
using AiCore.Templates.Enums;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services
{
    public sealed class AiEmoteService
    {
        public static void StartAttackEmote(ACreatureObject owner, ACreatureObject attacker = null)
        {
            if (owner.Target != null)
            {
                owner.UnSetState(CreatureState.Walking);
                if (!owner.IsInState(CreatureState.Attack))
                {
                    owner.SetState(CreatureState.Attack);
                    owner.CreatureController.CreatureAi.SetState(CreatureAiState.Attack);

                    owner.SendPacketNearbyObjects(new SP_Emotion(owner, EmotionType.Emote_Start2, 0, owner.Target.ObjectId));
                    owner.SendPacketNearbyObjects(new SP_Emotion(owner, EmotionType.AttackMode, 0, owner.Target.ObjectId));

                    AiNotifyService.OnEnterAttackState(owner.CreatureController.CreatureAi, attacker);
                }
            }
        }

        public static void StopAttackEmote(ACreatureObject owner)
        {
            owner.UnSetState(CreatureState.Attack);
            owner.CreatureController.CreatureAi.UnSetState(CreatureAiState.Attack);
            owner.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.LeaveAttackState, AiEnv.Default(owner));
            if (owner.Target is PlayerObject)
            {
                //STR_UI_COMBAT_NPC_RETURN
                //((PlayerCharacter)owner.Target).SendPacket()
            }
        }
        public static void StartWalkingEmote(ACreatureObject owner, MoveType moveType = MoveType.MovetypeWalk)
        {
            if (!owner.IsInState(CreatureState.Walking))
            {
                owner.SetState(CreatureState.Walking);
                owner.SendPacketNearbyObjects(new SP_Emotion(owner, moveType == MoveType.MovetypeRun ? EmotionType.Run : EmotionType.Walk));
            }
        }
        public static void StopWalkingEmote(ACreatureObject owner)
        {
            owner.UnSetState(CreatureState.Walking);
        }
        public static void StartReturningEmote(ACreatureObject owner)
        {
            owner.SendPacketNearbyObjects(new SP_Emotion(owner, EmotionType.Emote_Start2, 0, owner.Target.ObjectId));
            owner.SendPacketNearbyObjects(new SP_Emotion(owner, EmotionType.RegularMode, 0, owner.Target.ObjectId));
        }
        public static void StartIdlingEmote(ACreatureObject owner)
        {
            owner.SetState(CreatureState.NpcIdle);
            owner.CreatureController.CreatureAi.SetState(CreatureAiState.Idle);

            owner.SendPacketNearbyObjects(new SP_Emotion(owner, EmotionType.Emote_Start2, 0, owner.Target.ObjectId));
            owner.SendPacketNearbyObjects(new SP_Emotion(owner, EmotionType.RegularMode, 0, owner.Target.ObjectId));

            owner.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.EnterIdleState, AiEnv.Default(owner));
        }
        public static void StartDancingEmote(ACreatureObject owner, MotionType emotion)
        {
            owner.UnSetState(CreatureState.NpcIdle);
            owner.SetState(CreatureState.Active);
            owner.SendPacketNearbyObjects(new SP_Emotion(owner, emotion));
        }
    }
}
