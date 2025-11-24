using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Quests.Services;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "endquest")]
    public sealed class EndQuestCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            int questId = int.Parse(parameters[0]);
            if (!admin.QuestList.Contains(questId))
            {
                if (QuestService.StartQuest(admin, questId))
                    goto EndQuest;
                return;
            }

            EndQuest:
                QuestService.EndQuest(admin, admin.QuestList[questId]);
        }
    }
}
