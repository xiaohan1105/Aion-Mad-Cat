using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Quests.Services;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "addquest")]
    public class AddQuestCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            int questId = int.Parse(parameters[0]);
            if (!admin.QuestList.Contains(questId))
            {
                QuestService.StartQuest(admin, questId);
            }
        }
    }
}
