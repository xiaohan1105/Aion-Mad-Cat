using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameToggleAttackableStatusFlag : ToggleAttackableStatusFlag
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.Owner.ChangeType(npcAi.Owner.Type == CreatureType.Attackable ? CreatureType.Peace : CreatureType.Attackable);
        }
    }
}
