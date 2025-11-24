using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.Quests.Engines;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Items.Services
{
    public sealed class DropService
    {
        public static void RegisterDrop(NpcObject dropedNpc)
        {
            var looters = new HashSet<PlayerObject>();
            var mostDamaged = dropedNpc.AttackController.MostDamaged;
            float dropBoost = 1f;
            PlayerObject mostDmgPlayer;
            if (mostDamaged is PlayerObject)
            {
                mostDmgPlayer = mostDamaged as PlayerObject;
                if (mostDmgPlayer.InParty)
                {
                    var type = mostDmgPlayer.PlayerParty.LootTeamRules.RuleType;
                    switch (type)
                    {
                        case LootRuleType.FreeForAll:
                            looters = mostDmgPlayer.PlayerParty.Members.Select(m => m.Object).ToHashSet();
                            break;
                        case LootRuleType.RoundRobin:
                            break;//TODO
                        case LootRuleType.Leader:
                            looters.Add(mostDmgPlayer);
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    looters.Add(mostDmgPlayer);
                }
                dropBoost += mostDmgPlayer.PlayerStats.ReposteEnergy > 0 ? 0.1f : 0f;//10% bonus
                dropBoost += mostDmgPlayer.DropBoostRation;
            }
            else return;
            uint[] playerIds = looters.Select(p => p.ObjectId).ToArray();
            var dropItems = new List<DropItem>();
            if (dropedNpc.NpcTemplate.ItemsInfos != null)
            {
                var itemInfo = dropedNpc.NpcTemplate.ItemsInfos;
                if (Utility.Probability(itemInfo.CashRropProb, 10000000))
                {
                    dropItems.Add(new DropItem((byte)dropItems.Count, Storage.KinahId, (uint)Utility.Random.Next(itemInfo.MinCashAmount, itemInfo.MaxCashAmount), false, playerIds));
                }
                int[] groupCounts = new int[] { 0, 0, 0 };
                ItemTemplate itemTemplate;
                byte tryCount = 0;
                do
                {
                    if (itemInfo.DropItems != null)
                    {
                        foreach (var item in itemInfo.DropItems)
                        {
                            if (item.DropGroupIdx == 2 && tryCount != 0) continue;
                            if (item.DropGroupIdx == 2 || groupCounts[item.DropGroupIdx] < itemInfo.DropGroups[item.DropGroupIdx].DropGroupMax)
                            {
                                if (Utility.Probability((int)(item.Prob + dropBoost), 10000000))
                                {
                                    if (DataManager.Instance.ItemTemplates.Contains(item.ItemName))
                                    {
                                        groupCounts[item.DropGroupIdx]++;
                                        itemTemplate = DataManager.Instance.ItemTemplates[item.ItemName];
                                        dropItems.Add(new DropItem((byte)dropItems.Count, itemTemplate.Id, item.Count, false, playerIds));
                                    }
                                }
                            }
                        }
                    }
                    if(itemInfo.CommonDrops != null)
                    {
                        CommonDrop commonDrop;
                        foreach (var commonItems in itemInfo.CommonDrops)
                        {
                            if (commonItems.CommonDropGroupIdx == 2 && tryCount != 0) continue;
                            if (commonItems.CommonDropGroupIdx == 2 || groupCounts[commonItems.CommonDropGroupIdx] < itemInfo.DropGroups[commonItems.CommonDropGroupIdx].DropGroupMax)
                            {
                                if (DataManager.Instance.CommonDrops.Contains(commonItems.CommonDropName))
                                {
                                    commonDrop = DataManager.Instance.CommonDrops[commonItems.CommonDropName];
                                    if(commonDrop.Items != null)
                                    {
                                        foreach (var item in commonDrop.Items)
                                        {
                                            if (commonItems.CommonDropGroupIdx == 2 && tryCount != 0) continue;
                                            if (commonItems.CommonDropGroupIdx == 2 || groupCounts[commonItems.CommonDropGroupIdx] < itemInfo.DropGroups[commonItems.CommonDropGroupIdx].DropGroupMax)
                                            {
                                                if (Utility.Probability((int)(item.Prob + dropBoost), 10000000))
                                                {
                                                    if (DataManager.Instance.ItemTemplates.Contains(item.ItemName))
                                                    {
                                                        groupCounts[commonItems.CommonDropGroupIdx]++;
                                                        itemTemplate = DataManager.Instance.ItemTemplates[item.ItemName];
                                                        dropItems.Add(new DropItem((byte)dropItems.Count, itemTemplate.Id, item.Count, false, playerIds));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    tryCount++;
                } while (groupCounts[0] < itemInfo.DropGroups[0].DropGroupMin && groupCounts[0] < itemInfo.DropGroups[0].DropGroupMax &&
                    groupCounts[1] < itemInfo.DropGroups[1].DropGroupMin && groupCounts[1] < itemInfo.DropGroups[1].DropGroupMax);
            }
            QuestEngine.Instance.OnRegisterDrop(mostDmgPlayer, dropedNpc, ref dropItems, ref looters);
            dropedNpc.RegisterDrop(dropItems);
            foreach (var player in looters)
            {
                player.SendPacket(new SP_DropStatus(dropedNpc.ObjectId, DropStatus.Free));
            }
            if (mostDmgPlayer.PetList.ActivePet?.PetController.Looting ?? false)
            {
                mostDmgPlayer.PetList.ActivePet.PetController.AutoLoot(dropedNpc);
            }
            if (mostDmgPlayer.FamiliarList.ActiveFailiar?.FamiliarController.Looting ?? false)
            {
                mostDmgPlayer.FamiliarList.ActiveFailiar.FamiliarController.AutoLoot(dropedNpc);
            }
            if (dropItems.Count == 0)
            {
                dropedNpc.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn droped npc empty drop {dropedNpc.ObjectId} {dropedNpc.Name}", () =>
                {
                    if (dropedNpc?.WorldPosition.Spawned ?? false) dropedNpc.Controller.Delete();
                }, 1000));//1sec
            }
            else
            {
                dropedNpc.CreatureController.AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Despawn droped npc empty drop {dropedNpc.ObjectId} {dropedNpc.Name}", () =>
                {
                    if (dropedNpc?.WorldPosition.Spawned ?? false)
                    {
                        //TODO Set free for all -> in npc controller TODO continue!
                        dropedNpc.SendPacketNearbyObjects(new SP_DropStatus(dropedNpc.ObjectId, DropStatus.Free));
                    }
                }, 240000));//4 mins
            }
        }
    }
}
