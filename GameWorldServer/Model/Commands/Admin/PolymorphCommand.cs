using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "polymorph")]
    public sealed class PolymorphCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            int modelId;
            if (int.TryParse(parameters[0], out modelId))
            {
                admin.TransformController.Transform(modelId, TransformType.Pc);
            }
            else
            {
                admin.TransformController.Transform(Utility.Normalize(parameters[0]), TransformType.Pc);
            }
        }
    }
}
