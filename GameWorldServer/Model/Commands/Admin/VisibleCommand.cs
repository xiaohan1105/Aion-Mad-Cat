using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Skills.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "visible")]
    public sealed class VisibleCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            admin.EffectController.UnSetAbnormalState(AbnormalState.Invisible);

            admin.CreatureController.CancelCast();

            admin.SetVisualState(CreatureVisualState.Visible);
        }
    }
}
