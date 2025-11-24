using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "setstate")]
    public class CreatureStateSetCommands
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if(admin.Target != null && admin.Target is ACreatureObject)
            {
                //((ACreatureObject)admin.Target).SetStateAll((CreatureState)short.Parse(parameters[0]));
                //admin.SendPacket(new SP_DespawnObject(admin.Target));
                //admin.SendPacket(new SP_NpcDetails(admin.Target as NpcObject));
                //admin.SendPacket(new SP_Emotion(admin.Target as ACreatureObject, (EmotionType)short.Parse(parameters[0])));
                AttackResult attackResult = new AttackResult(10, Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums.AttackStatus.NormalHit);
                admin.Target.SendPacketNearbyObjects(new SP_Attack(admin.Target as ACreatureObject, admin, 1, 1000, Model.AttackType.Physical, attackResult));
            }
        }
    }
}
