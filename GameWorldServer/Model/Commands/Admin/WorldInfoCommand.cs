using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using System.Text;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "worldinfo")]
    public sealed class WorldInfoCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            var level = admin.WorldPosition.LevelInstance;
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"World name: {level.WorldMapParent.WorldIdTemplate.Name} Id: {level.WorldId}");
            stringBuilder.AppendLine($"Object Count: {level.Objects.Count}");
            stringBuilder.AppendLine("Spawn Condition Variables:");
            foreach (var item in level.SpawnConditionVariables)
            {
                stringBuilder.AppendLine($"{item.Key} -> {item.Value}");
            }
            admin.SendMessage(stringBuilder.ToString());
        }
    }
}
