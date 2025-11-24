using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Quests.Enums;
using QuestCore.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsTargetQuestState : IsTargetQuestState
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            var target = env.GetWho(Target);
            if(target is PlayerObject)
            {
                if(((PlayerObject)target).QuestList.Contains(QuestId) && ((PlayerObject)target).QuestList[QuestId].State == QuestProgress)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
