using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Broker.Services;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using System.Linq;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "save")]
    public sealed class SaveDatabaseCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            switch (parameters[0])
            {
                case "inventory":
                    foreach (var storage in admin.Storages)
                    {
                        GameDbCollection.Instance.Items.SaveObjects(storage.Items.Select(i => i.DBItem));
                        var items = storage.Items;
                        foreach (var item in items)
                        {
                            GameDbCollection.Instance.ItemStones.SaveObjects(item.Manastones.Select(s => s?.DBItemStone ?? null));
                            if (item.HasCompound)
                                GameDbCollection.Instance.ItemStones.SaveObjects(item.CompoundManastones.Select(s => s?.DBItemStone ?? null));

                            GameDbCollection.Instance.ItemGodStones.SaveObject(item.Godstone?.DBGodStone ?? null);
                            GameDbCollection.Instance.ItemIdianStones.SaveObject(item.Idianstone?.DBIdianStone ?? null);
                        }
                    }
                    admin.SendMessage("Saved inventory in database!");
                    break;
                case "skills":
                    GameDbCollection.Instance.Skills.SaveObjects(admin.SkillList.Skills.Select(s => s.DBPlayerSkill));
                    admin.SendMessage("Saved skills in database!");
                    break;
                case "player":
                    GameDbCollection.Instance.Players.SaveObject(admin.PlayerTemplate.DBPlayer);
                    GameDbCollection.Instance.Appearances.SaveObject(admin.Appearance.DBAppearance);
                    GameDbCollection.Instance.ClientSettings.SaveObject(admin.ClientSetting.DBClientSetting);
                    admin.SendMessage("Saved player in database!");
                    break;
                case "rank":
                    GameDbCollection.Instance.AbyssRanks.SaveObject(admin.AbyssRank.DBAbyssRank);
                    admin.SendMessage("Saved player in database!");
                    break;
                case "broker":
                    BrokerService.Instance.StoreItems();
                    break;
                default:
                    admin.SendMessage("Command: //save <inventory, skills, player, rank>");
                    break;
            }
        }
    }
}
