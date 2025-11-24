using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.World.Templates;
using GameWorldServer.Network.Aion.Server;
using MathCore;
using System.Linq;

namespace GameWorldServer.Model.World.Services
{
    public class TeleportService
    {
        static readonly int DefaultTeleportDelay = 2200;
        public static void TeleportToAlias(PlayerObject player, string aliasName, int worldId = 0, bool showFx = true)
        {
            WorldTemplate world = null;
            if (worldId == 0)
            {
                foreach (var worldTemplate in DataManager.Instance.WorldTemplates.Values)
                {
                    if (worldTemplate.LocationAliasList.ContainsKey(aliasName))
                    {
                        world = worldTemplate;
                        break;
                    }
                }
            }
            else if (DataManager.Instance.WorldTemplates.Contains(worldId))
            {
                world = DataManager.Instance.WorldTemplates[worldId];
            }

            if (world?.LocationAliasList.ContainsKey(aliasName) ?? false)
            {
                var alias = world.LocationAliasList[aliasName];
                TeleportTo(player, worldId, alias.Points[0].Position, alias.Points[0].Dir, player.WorldPosition.WorldId == worldId ? player.WorldPosition.InstanceId : 0, showFx);
            }
        }
        public static void TeleportTo(PlayerObject player, int worldId, float x, float y, float z, int heading, uint instanceId = 0, bool showFx = true)
        {
            TeleportTo(player, worldId, new Vector3F(x, y, z), heading, instanceId);
        }

        public static void TeleportToBindPosition(PlayerObject player)
        {
            TeleportTo(player, player.BindPosition.WorldId, player.BindPosition.Position, player.BindPosition.Heading, player.WorldPosition.InstanceId);
        }

        public static void TeleportToAirline(PlayerObject player, NpcObject npcTarget, int airlineId)
        {
            if (DataManager.Instance.Airlines.Contains(npcTarget.NpcTemplate.AirlinesName))
            {
                var airline = DataManager.Instance.Airlines[npcTarget.NpcTemplate.AirlinesName];

                var selectedAirline = airline.AirlineList.Where(a => a.Airport.Id == airlineId).SingleOrDefault();

                if (selectedAirline == default) return;

                if(!CheckKinaForTransportation(player, selectedAirline))
                    return;

                var airport = selectedAirline.Airport;

                var world = DataManager.Instance.WorldTemplates[airport.World];

                var alias = world.LocationAliasList[airport.LocationAlias];

                if (selectedAirline.FlightPathGroupId != 0)
                {
                    player.PlayerMoveController.StartAirlineFly(selectedAirline.FlightPathGroupId);
                }
                else
                {
                    TeleportTo(player, world.Id, alias.Points[0].Position, alias.Points[0].Dir);
                }
            }
        }

        public static void TeleportToHotsport(PlayerObject player, int hotspotId, int price)
        {
            if(DataManager.Instance.Hotspots.Contains(hotspotId))
            {
                var hotspot = DataManager.Instance.Hotspots[hotspotId];
                var world = DataManager.Instance.WorldTemplates[hotspot.World];

                int worldId = world.Id;
                Vector3F position = hotspot.Position;
                short heading = hotspot.Dir;

                if (price != hotspot.RequiredBaseGold) return;

                ThreadPoolManager.Schedule($"HotspotTeleport_{player.ObjectId}", () =>
                {
                    player.SendPacket(new SP_HotspotTeleport(3, player, hotspotId));

                    if (!CheckKinaForTransportation(player, price))
                        return;

                    TeleportTo(player, world.Id, position, heading);
                }, 10000);
                player.SendPacket(new SP_HotspotTeleport(1, player, hotspotId));
            }
        }

        public static void TeleportTo(PlayerObject player, int worldId, Vector3F coordinate, int heading, uint instanceId = 0, bool showFx = true)
        {
            if (player.WorldPosition.WorldId != worldId)
            {
                //TODO On Leave World
            }
            else
            {
                instanceId = player.WorldPosition.InstanceId;
            }
            SendLocation(player, worldId, instanceId, coordinate, (byte)heading, showFx);
        }
        static void SendLocation(PlayerObject player, int worldId, uint instanceId, Vector3F coordinate, byte heading, bool showFx)
        {
            bool isInstance = DataManager.Instance.WorldIdTemplates[worldId].IsInstance;
            if (showFx || player.WorldPosition.WorldId != worldId)
                player.SendPacket(new SP_TeleportToLocation(TeleportAnimation.Beam, (uint)worldId, instanceId, isInstance, coordinate, heading));
            ThreadPoolManager.Schedule($"Teleport_{player.WorldPosition}_{player.Name}", () =>
            {
                ChangePosition(player, worldId, instanceId, coordinate, heading);
            }, DefaultTeleportDelay);
        }

        static void ChangePosition(PlayerObject player, int worldId, uint instanceId, Vector3F coordinate, byte heading)
        {
            player.PlayerMoveController.EndFly(true, false);
            WorldService.Instance.Despawn(player);
            int currentWorldId = player.WorldPosition.WorldId;
            WorldService.Instance.SetPosition(player, worldId, coordinate, heading, instanceId);
            if (player.PetList.ActivePet != null)
            {
                WorldService.Instance.SetPosition(player.PetList.ActivePet, worldId, coordinate, heading, instanceId);
            }
            if (player.PlayerController.Summon != null)
            {
                WorldService.Instance.SetPosition(player.PlayerController.Summon, worldId, coordinate, heading, instanceId);
            }
            if (currentWorldId == worldId)
            {
                player.SendPacket(new SP_PlayerDetails(player));
                player.SendPacket(new SP_PlayerStats());
                player.SendPacket(SP_Animations.CreateActiveAnimations(player));
                player.NearbyList.ClearList();
                WorldService.Instance.Spawn(player);
                if (player.PetList.ActivePet != null)
                {
                    player.PetList.ActivePet.NearbyList.ClearList();
                    WorldService.Instance.Spawn(player.PetList.ActivePet);
                }
                if (player.FamiliarList.ActiveFailiar != null)
                {
                    player.PlayerController.OnSpawnFamiliar(player.FamiliarList.ActiveFailiar);
                }
            }
            else
            {
                player.SendPacket(new SP_ChannelInfo());
                player.SendPacket(new SP_PlayerLocation(player));
            }
            if (player.Guild != null)
            {
                player.Guild.SendPacket(new SP_GuildMemberUpdate(player.Guild.GetMember(player.ObjectId)));
            }
        }

        static bool CheckKinaForTransportation(PlayerObject player, AirlineTranspor airline)
        {
            return CheckKinaForTransportation(player, airline.Fee);//TODO Price
        }

        static bool CheckKinaForTransportation(PlayerObject player, int price)
        {
            if (player.Inventory.Kinah < price)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_NOT_ENOUGH_KINA(price));
                return false;
            }
            ItemService.RemoveKinah(player, price, ItemUpdateType.DecreaseKinahFly);
            return true;
        }
    }
}
