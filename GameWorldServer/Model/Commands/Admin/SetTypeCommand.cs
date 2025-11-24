using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "settype")]
    public sealed class SetTypeCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if (admin.Target == null || !(admin.Target is ACreatureObject)) return;
            var target = admin.Target as ACreatureObject;
            int id;
            if (int.TryParse(parameters[0], out id))
            {
                target.ChangeType((CreatureType)id);
            }
        }
    }
}
