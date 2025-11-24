using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "info")]
    public sealed class InfoCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            var target = admin.Target;
            if (target != null)
            {
                if (target is NpcObject npcTarget)
                {
                    admin.SendMessage($"[Info about target]\nName: {npcTarget.Name}\nId: {npcTarget.TemplateId} / ObjectId: {npcTarget.ObjectId}\nEditorId: {npcTarget.EditorId}");
                    admin.SendMessage($"[Spawn Info]\nName: {npcTarget.SpawnLocation.Name} Pos: {npcTarget.SpawnPoint}");
                    admin.SendMessage($"Ai: {npcTarget.NpcTemplate.AiName}\nAi Type: {npcTarget.CreatureController.CreatureAi.GetType()}\nTribe: {npcTarget.Tribe.Name} -> {npcTarget.TribeCharacterType(admin)}");
                    admin.SendMessage($"Function type: {npcTarget.NpcTemplate.NpcFunctionType}");
                }
                if (target is PlayerObject player)
                {
                    admin.SendMessage($"[Info about target]\nName: {player.Name}\nId: {player.ModelId} / ObjectId: {player.ObjectId}");
                    admin.SendMessage($"Tribe: {player.Tribe.Name} State: {player.State}");
                }
                if (parameters.Length > 0)
                {
                    switch(parameters[0])
                    {
                        case "stats":
                            if (target is ACreatureObject creature)
                            {
                                admin.SendMessage($"[Stats]");
                                admin.SendMessage($"Speed: {creature.CreatureStats.Speed.Value}");
                                admin.SendMessage($"Attack delay: {creature.CreatureStats.AttackDelay.Value}");
                                admin.SendMessage($"Attack range: {creature.CreatureStats.AttackRange.Value}");
                            }
                            break;
                    }
                }
            }
        }
    }
}
