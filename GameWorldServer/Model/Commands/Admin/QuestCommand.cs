using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Quests.Services;
using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "quest")]
    public sealed class QuestCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            string type = parameters[0];
            int questId = int.Parse(parameters[1]);
            switch (type)
            {
                case "sections":
                    if(admin.QuestList.Contains(questId))
                    {
                        var quest = admin.QuestList[questId];
                        if(parameters.Length == 2)
                        {
                            admin.SendMessage($"{quest.Sections}");
                            return;
                        }
                        byte value = byte.Parse(parameters[2]);
                        if(parameters.Length > 3)
                        {
                            byte index = byte.Parse(parameters[3]);
                            quest.SetSection(index, value);
                        }
                        else
                        {
                            quest.SetSection(value);
                        }
                        admin.SendPacket(new SP_QuestAction(QuestAction.Steps, quest));
                    }
                    break;
                case "start":
                    if (!admin.QuestList.Contains(questId))
                    {
                        int sections = 0;
                        if(parameters.Length > 2)
                        {
                            sections = int.Parse(parameters[2]);
                        }
                        QuestService.StartQuest(admin, questId, sections);
                    }
                    break;
                case "delete":
                    if (admin.QuestList.Contains(questId))
                    {
                        QuestService.RemoveQuest(admin, questId);
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
