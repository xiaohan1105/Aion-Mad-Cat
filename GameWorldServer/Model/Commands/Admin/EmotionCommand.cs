using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "emotion")]
    public sealed class EmotionCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if (parameters.Length == 0) return;

            var target = admin.Target == null ? admin : admin.Target;

            if (target is ACreatureObject)
            {
                target.SendPacketNearbyObjects(new SP_Emotion(target as ACreatureObject, (EmotionType)int.Parse(parameters[0]), (MotionType)int.Parse(parameters[1])), true);
            }
        }
    }
}
