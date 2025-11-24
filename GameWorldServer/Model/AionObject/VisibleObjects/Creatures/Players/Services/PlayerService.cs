using Common.Database;
using Common.Models;
using Common.Models.Enums;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Config.Model;
using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Database.Model;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets;
using GameWorldServer.Model.Animations;
using GameWorldServer.Model.Animations.Containers;
using GameWorldServer.Model.Borad.Services;
using GameWorldServer.Model.CP;
using GameWorldServer.Model.CP.Containers;
using GameWorldServer.Model.Enums;
using GameWorldServer.Model.Guilds.Services;
using GameWorldServer.Model.Luna;
using GameWorldServer.Model.Luna.Services;
using GameWorldServer.Model.Mail;
using GameWorldServer.Model.Mail.Containers;
using GameWorldServer.Model.Mail.Services;
using GameWorldServer.Model.Quests;
using GameWorldServer.Model.Quests.Containers;
using GameWorldServer.Model.Quests.Services;
using GameWorldServer.Model.Rankings.Abyss;
using GameWorldServer.Model.Recipes;
using GameWorldServer.Model.Recipes.Containers;
using GameWorldServer.Model.Skills.Containers;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Titles;
using GameWorldServer.Model.Titles.Containers;
using GameWorldServer.Model.World;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services
{
    [Startup(StartupType.Other)]
    public sealed class PlayerService : Singleton<PlayerService>, IStartup
    {
        private List<string> CharacterNames = new List<string>();

        public void Initialize()
        {
            CharacterNames.AddRange(GameDbCollection.Instance.Players.GetObjects().Select(o => o.Name));
        }
        public bool CheckNameExists(string name)
        {
            return CharacterNames.Contains(name);
        }
        /// <summary>
        /// Character load for character selecting
        /// </summary>
        /// <param name="account"></param>
        public static void LoadPlayersTo(Account account)
        {
            IEnumerable<DBPlayer> players = GameDbCollection.Instance.Players.Query
                .Join<DBAppearance>(p => p.Id).InnerJoin(a => a.PlayerId)
                .Join<DBClientSetting>(p => p.Id).InnerJoin(a => a.PlayerId)
                .Where(p => p.AccountId).Equal(account.Id).Execute().GetObjects();

            account.Connection.AionConnection().PlayerCharacters = new List<PlayerTemplate>();
            PlayerAppearance appearance;
            ClientSetting setting;
            PlayerMails mails;
            IEnumerable<ItemObject> equipments;
            foreach (var player in players)
            {
                appearance = player.GetJoinData<DBAppearance>().CastObject<PlayerAppearance>();
                setting = player.GetJoinData<DBClientSetting>().CastObject<ClientSetting>();
                equipments = GameDbCollection.Instance.Items.Query
                    .Where(i => i.PlayerId).Equal(player.Id).And().Where(i => i.EquipSlot).GreaterThan(0)
                    .Execute().GetObjects().CastObjects<ItemObject>();
                mails = new PlayerMails(player.Id, GameDbCollection.Instance.Mails.FindAll(m => m.RecipientId, player.Id).CastObjects<PlayerMail>());
                account.Connection.AionConnection().PlayerCharacters.Add(new PlayerTemplate(player, appearance, equipments, mails, setting));
            }
        }
        public static PlayerTemplate GetFullPlayerTemplate(uint playerId, int accountId)
        {
            var dBPlayer = GameDbCollection.Instance.Players.Query
                .Join<DBAppearance>(p => p.Id).InnerJoin(a => a.PlayerId)
                .Join<DBClientSetting>(p => p.Id).InnerJoin(a => a.PlayerId)
                .Join<DBBindPosition>(p => p.Id).InnerJoin(a => a.PlayerId)
                .Where(p => p.Id).Equal(playerId).Execute().GetObject();

            var appearance = dBPlayer.GetJoinData<DBAppearance>().CastObject<PlayerAppearance>();
            var clientSetting = dBPlayer.GetJoinData<DBClientSetting>().CastObject<ClientSetting>();
            var bindPosition = dBPlayer.GetJoinData<DBBindPosition>().CastObject<WorldBindPosition>();
            var luna = LunaService.GetPlayerLuna(playerId);
            var board = BoardService.Instance.GetPlayerBoard(playerId);
            var mails = MailService.GetPlayerMail(playerId);

            var skillList = SkillService.GetPlayerSkillList(playerId);
            var cpList = new PlayerCpList(playerId, GameDbCollection.Instance.CreationPoints.FindAll(a => a.PlayerId, playerId).CastObjects<PlayerCP>());
            var recipeList = new PlayerRecipeList(playerId, GameDbCollection.Instance.Recipes.FindAll(a => a.PlayerId, playerId).CastObjects<PlayerRecipe>());
            var titles = new PlayerTitles(playerId, GameDbCollection.Instance.Titles.FindAll(a => a.PlayerId, playerId).CastObjects<PlayerTitle>());
            var animations = new PlayerAnimations(playerId, GameDbCollection.Instance.Animations.FindAll(a => a.PlayerId, playerId).CastObjects<PlayerAnimation>());
            var questList = new PlayerQuestList(playerId, GameDbCollection.Instance.Quests.FindAll(a => a.PlayerId, playerId).CastObjects<PlayerQuest>());
            var items = ItemService.GetPlayerItems(playerId, accountId);
            var pets = GameDbCollection.Instance.Pets.FindAll(p => p.PlayerId, playerId).CastObjects<PetObject>();
            var familiars = GameDbCollection.Instance.Familiars.FindAll(m => m.PlayerId, playerId).CastObjects<FamiliarObject>();

            foreach (var item in items.Where(i => i.Equiped))
            {
                if (item.ModelTemplate.SkinSkill != null)
                {
                    if (DataManager.Instance.SkillTemplates.Contains(item.ModelTemplate.SkinSkill))
                        skillList.Add(DataManager.Instance.SkillTemplates[item.ModelTemplate.SkinSkill], 1, null, false);
                }
                if (item.EnchantSkillBoostId != 0 && skillList.Contains((ushort)item.EnchantSkillBoostId))
                {
                    skillList[(ushort)item.EnchantSkillBoostId].AddBonusLvl(item.EnchantSkillBoostLvl);
                }
                if (item.HasEnchantSkills)
                {
                    foreach (var skill in item.ExceedSkills)
                    {
                        if (DataManager.Instance.SkillTemplates.Contains(skill))
                            skillList.Add(DataManager.Instance.SkillTemplates[skill], 1, null, false);
                    }
                }
            }

            var template = new PlayerTemplate(dBPlayer, appearance, bindPosition, skillList, cpList, recipeList, questList, titles, animations, luna, board, mails, items, pets, familiars, clientSetting);

            return template;
        }
        public static PlayerCreateResponse CreatePlayerTemplate(Account account, string name, Gender gender, Race race, PlayerClass playerClass, bool jumping, DBAppearance appearance, out PlayerTemplate resultTemplate)
        {
            resultTemplate = null;

            if (name.Length > 32) return PlayerCreateResponse.InvalidName;
            if (account.Connection.AionConnection().PlayerCharacters.Count >= 8) return PlayerCreateResponse.LimitExceeded;
            if (Instance.CheckNameExists(name)) return PlayerCreateResponse.NameAlreadyUsed;

            DBPlayer dBPlayer = new DBPlayer((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players), account.Id, name);

            dBPlayer.Gender = gender;
            dBPlayer.Race = race;
            dBPlayer.Class = playerClass;
            appearance.PlayerId = dBPlayer.Id;

            PlayerSkillList skills;
            List<ItemObject> items;
            PlayerQuestList quests;

            if (jumping)
            {
                var template = DataManager.Instance.JumpingPlayers.Values.FirstOrDefault(j => j.Class == playerClass && j.Race == race);

                if (template == null) goto rollback;

                dBPlayer.Experience = DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(template.Level, race);
                dBPlayer.WorldId = template.WorldId;
                dBPlayer.Position = template.Position;
                dBPlayer.Heading = template.Heading;

                dBPlayer.Jumped = true;

                dBPlayer.StorageCubeLvl = template.InventoryLvl;

                skills = SkillService.GetJumpingPlayerSkillList(dBPlayer.Id, template);
                items = ItemService.GetJumpingItems(dBPlayer.Id, template);
                quests = QuestService.GetJumpingQuests(dBPlayer.Id, template);
            }
            else
            {
                StartPointTemplate startPoint = DataManager.Instance.PlayerInitialInfo[race];

                dBPlayer.Experience = DataManager.Instance.PlayerExperienceSet.GetLevelStartExp(1, race);
                dBPlayer.WorldId = startPoint.WorldId;
                dBPlayer.X = startPoint.X;
                dBPlayer.Y = startPoint.Y;
                dBPlayer.Z = startPoint.Z;
                dBPlayer.Heading = startPoint.Heading;

                dBPlayer.Jumped = false;

                skills = SkillService.GetStarterPlayerSkillList(dBPlayer.Id, race, playerClass);
                items = ItemService.GetStarterItems(dBPlayer.Id, playerClass);
                quests = new PlayerQuestList(dBPlayer.Id);
            }

            var board = BoardService.Instance.GetPlayerBoard(dBPlayer.Id);

            resultTemplate = new PlayerTemplate(dBPlayer, new PlayerAppearance(appearance), new WorldBindPosition(dBPlayer.Id), skills, new PlayerCpList(dBPlayer.Id), new PlayerRecipeList(dBPlayer.Id), quests, new PlayerTitles(dBPlayer.Id), new PlayerAnimations(dBPlayer.Id), new PlayerLuna(dBPlayer.Id), board, new PlayerMails(dBPlayer.Id), items, new List<PetObject>(), new List<FamiliarObject>(), new ClientSetting(dBPlayer.Id));

            AbyssRank newRank = new AbyssRank(dBPlayer.Id);
            newRank.DBAbyssRank.Name = name;
            newRank.DBAbyssRank.Gender = gender;
            newRank.DBAbyssRank.Race = race;
            newRank.DBAbyssRank.Class = playerClass;
            newRank.DBAbyssRank.Experience = dBPlayer.Experience;

            if (!GameDbCollection.Instance.Players.SaveObject(resultTemplate.DBPlayer)) goto rollback;
            if (!GameDbCollection.Instance.Appearances.SaveObject(resultTemplate.Appearance.DBAppearance)) goto rollback;
            if (!GameDbCollection.Instance.ClientSettings.SaveObject(resultTemplate.ClientSetting.DBClientSetting)) goto rollback;
            if (!GameDbCollection.Instance.BindPositions.SaveObject(resultTemplate.BindPosition.DBBindPosition)) goto rollback;
            if (!GameDbCollection.Instance.Skills.SaveObjects(resultTemplate.SkillList.Skills.Select(s => s.DBPlayerSkill))) goto rollback;
            if (!GameDbCollection.Instance.Items.SaveObjects(resultTemplate.Items.Select(i => i.DBItem))) goto rollback;
            if (!GameDbCollection.Instance.Quests.SaveObjects(resultTemplate.QuestList.Quests.Select(i => i.DBPlayerQuest))) goto rollback;
            if (!GameDbCollection.Instance.Lunas.SaveObject(resultTemplate.Luna.DBPlayerLuna)) goto rollback;

            goto suceess;

            rollback:
            {
                GameDbCollection.Instance.Players.RemoveObject(resultTemplate.DBPlayer);
                return PlayerCreateResponse.DatabaseError;
            }

            suceess:
            {
                AbyssPlayerService.Instance.AddNewAbyssRank(newRank);
                account.Connection.AionConnection().PlayerCharacters.Add(resultTemplate);
                Instance.CharacterNames.Add(resultTemplate.Name);
                return PlayerCreateResponse.Success;
            }
        }
        public static void DeleteCharacter(Account account, uint playerId)
        {
            List<PlayerTemplate> players = account.Connection.AionConnection().PlayerCharacters;
            foreach (var player in players)
            {
                if (player.Id == playerId)
                {
                    player.DeletetionTime = DateTime.Now.AddMinutes(5);//5 minutes
                    GameDbCollection.Instance.Players.SaveObject(player.DBPlayer);
                    break;
                }
            }
            account.Connection.SendPacket(new SP_PlayerDeleteTime(playerId, 10800));
        }
        public static void RestoreCharacter(Account account, uint playerId)
        {
            List<PlayerTemplate> players = account.Connection.AionConnection().PlayerCharacters;
            foreach (var player in players)
            {
                if (player.Id == playerId)
                {
                    player.DeletetionTime = null;
                    GameDbCollection.Instance.Players.SaveObject(player.DBPlayer);
                    break;
                }
            }
            account.Connection.SendPacket(new SP_PlayerRestore(playerId, true));
        }
        public static PlayerObject CreatePlayer(PlayerTemplate template)
        {
            var player = new PlayerObject(template, new PlayerController());
            player.Controller.SetOwner(player);

            WorldService.Instance.SetPosition(player, template.WorldId, template.Position, template.Heading);

            if (template.GuildId != null)
            {
                player.Guild = GuildService.Instance.GetGuild(template.GuildId.Value);
            }

            player.Titles.InitializeExpirables(player);//Expirable
            player.Animations.InitializeExpirables(player);//Expirable
            player.SkillList.SkinSkillList.InitializeExpirables(player);//Expirable

            return player;
        }
        public static bool StorePlayer(PlayerObject player)
        {
            try
            {
                GameDbCollection.Instance.Players.SaveObject(player.PlayerTemplate.DBPlayer);
                GameDbCollection.Instance.Appearances.SaveObject(player.Appearance.DBAppearance);
                GameDbCollection.Instance.BindPositions.SaveObject(player.BindPosition.DBBindPosition);
                GameDbCollection.Instance.ClientSettings.SaveObject(player.ClientSetting.DBClientSetting);
                GameDbCollection.Instance.Skills.SaveObjects(player.SkillList.Skills.Select(s => s.DBPlayerSkill));
                GameDbCollection.Instance.SkinSkills.SaveObjects(player.SkillList.SkinSkillList.SkinSkills.Select(s => s.DBPlayerSkinSkill));

                GameDbCollection.Instance.CreationPoints.SaveObjects(player.PlayerCpList.PlayerCPs.Select(s => s.DBPlayerCp));
                GameDbCollection.Instance.CreationPoints.RemoveObjects(player.PlayerCpList.RemovePlayerCps.Select(s => s.Value.DBPlayerCp));
                player.PlayerCpList.RemovePlayerCps.Clear();

                foreach (var storage in player.Storages)
                {
                    GameDbCollection.Instance.Items.SaveObjects(storage.Items.Select(i => i.DBItem));
                    GameDbCollection.Instance.Items.RemoveObjects(storage.RemovedItems.Select(i => i.DBItem));
                    storage.RemovedItems.Clear();

                    var items = storage.Items;
                    foreach (var item in items)
                    {
                        GameDbCollection.Instance.ItemStones.SaveObjects(item.Manastones.Select(s => s?.DBItemStone ?? null));
                        if (item.HasCompound)
                            GameDbCollection.Instance.ItemStones.SaveObjects(item.CompoundManastones.Select(s => s?.DBItemStone ?? null));

                        GameDbCollection.Instance.ItemGodStones.SaveObject(item.Godstone?.DBGodStone ?? null);
                        GameDbCollection.Instance.ItemIdianStones.SaveObject(item.Idianstone?.DBIdianStone ?? null);

                        GameDbCollection.Instance.ItemEnchantmentRandomRanges.SaveObjects(item.DBItemEnchantmentRandomRanges.Values);
                    }
                }
                GameDbCollection.Instance.Quests.SaveObjects(player.QuestList.Quests.Select(q => q.DBPlayerQuest));
                GameDbCollection.Instance.Titles.SaveObjects(player.Titles.Titles.Select(t => t.DBPlayerTitle));
                GameDbCollection.Instance.Animations.SaveObjects(player.Animations.Animations.Select(t => t.DBPlayerAnimation));
                GameDbCollection.Instance.AbyssRanks.SaveObject(player.AbyssRank.DBAbyssRank);
                GameDbCollection.Instance.Pets.SaveObjects(player.PetList.Pets.Select(p => p.DBPet));
                GameDbCollection.Instance.Familiars.SaveObjects(player.FamiliarList.Familiars.Select(m => m.DBFamiliar));
                GameDbCollection.Instance.Familiars.RemoveObjects(player.FamiliarList.RemovedFamiliars.Select(m => m.DBFamiliar));
                player.FamiliarList.RemovedFamiliars.Clear();
                GameDbCollection.Instance.Lunas.SaveObject(player.Luna.DBPlayerLuna);
                GameDbCollection.Instance.LunaCosts.SaveObjects(player.Luna.Costs.Select(c => c.DBPlayerLunaCost));
                GameDbCollection.Instance.Boards.SaveObject(player.Board.DBBoard);

                return true;
            }
            catch (Exception e)
            {
                Log.Error($"playerid: {player.ObjectId} {player.Name} e:{e}");
                return false;
            }
        }
        public static void PlayerLevelUp(PlayerObject player, byte levelCount)
        {
            byte newLevel = (byte)(player.Level + levelCount);
            byte maxLevel = DataManager.Instance.PlayerExperienceSet.MaxLevel;

            if (newLevel > maxLevel) return;

            var newExp = DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(newLevel, player.Race) - 1;

            PlayerSetExp(player, newExp);
        }
        public static void PlayerLevelDown(PlayerObject player, byte levelCount)
        {
            byte newLevel = (byte)(player.Level - levelCount);
            byte maxLevel = DataManager.Instance.PlayerExperienceSet.MaxLevel;

            if (newLevel > maxLevel || newLevel < 1) return;

            var newExp = DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(newLevel, player.Race) - 1;

            PlayerSetExp(player, newExp);
        }
        public static bool PlayerSetExp(PlayerObject player, long newExp)
        {
            var oldCpLevelDelta = DataManager.Instance.PlayerExperienceSet.GetCpLevelDelta(player.Level, player.Race);

            var oldExp = player.Experience;

            byte maxLevel = GameConfig.Instance.MaxPlayerLvl;
            long maxExp = DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp((byte)(maxLevel + 1), player.Race);

            if (newExp > maxExp) newExp = maxExp;
            player.PlayerTemplate.Experience = newExp;

            PlayerLvLimit lvLimit;

            bool up = false;
            while (player.Level + 1 < maxLevel && (up = newExp > DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(player.Level, player.Race))
                || player.Level - 1 >= 0 && newExp < DataManager.Instance.PlayerExperienceSet.GetLevelStartExp(player.Level, player.Race))
            {
                lvLimit = DataManager.Instance.PlayerLevelLimitSet.GetLimit(player.Level, player.Race);
                if (up)
                {
                    if (lvLimit == null || player.QuestList.IsCompleted(lvLimit.QuestId))
                    {
                        player.PlayerTemplate.Level++;
                    }
                    else
                    {
                        player.PlayerTemplate.Experience = DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(lvLimit.LevelLimit, player.Race);
                        player.PlayerController.DisplaySystemMessage(lvLimit.SystemMessagePck);
                        break;
                    }
                }
                else
                {
                    player.PlayerTemplate.Level--;
                }
                player.PlayerController.UpdatePlayer();
            }
            if (oldExp != player.Experience)
                player.PlayerController.OnChangeExp();

            if (oldCpLevelDelta != DataManager.Instance.PlayerExperienceSet.GetCpLevelDelta(player.Level, player.Race))
            {
                player.PlayerController.UpdateCpPoint();
            }
            return oldExp != player.Experience;
        }
        public static void PlayerAddExp(PlayerObject player, long exp, RewardType rewardType = RewardType.None, int nameId = 0)
        {
            exp += player.PlayerTemplate.ExperienceOverflow;

            byte newLvl = DataManager.Instance.PlayerExperienceSet.GetLevelFromExp(player.Experience + exp, player.Race);

            player.PlayerTemplate.ExperienceOverflow = 0;

            PlayerLvLimit lvLimit;

            long limitExp;

            for (byte i = player.Level; i <= newLvl; i++)
            {
                lvLimit = DataManager.Instance.PlayerLevelLimitSet.GetLimit(i, player.Race);
                if (lvLimit != null && !player.QuestList.IsCompleted(lvLimit.QuestId))
                {
                    limitExp = DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(lvLimit.LevelLimit, player.Race);
                    exp = Math.Abs(limitExp - (player.Experience + exp));
                    player.PlayerTemplate.ExperienceOverflow += Math.Abs(limitExp - exp);
                    player.PlayerController.DisplaySystemMessage(lvLimit.SystemMessagePck);
                    break;
                }
            }

            if (PlayerSetExp(player, player.Experience + exp))
                player.PlayerController.OnAddExp(exp, rewardType, nameId);
        }
        public static void InventoryGrowth(PlayerObject player, int cubeLvl, int extraSlotLvl = 0)//TODO inventory cube lvls
        {
            var oldSize = player.Inventory.CubeLevel;
            player.Inventory.CubeLevel = (byte)(cubeLvl + extraSlotLvl);
            player.PlayerTemplate.StorageCubeLvl = player.Inventory.CubeLevel;
            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_EXTEND_INVENTORY_SIZE_EXTENDED(((oldSize - cubeLvl) * 9).ToString()));
            player.PlayerController.OnUpdateStorage(player.Inventory);
        }
        public static void InventoryGrowth(PlayerObject player, bool item)
        {
            if (!item)
            {
                long price;
                if (!ItemService.RemoveKinah(player, price = PricesService.Instance.GetInventoryGrowthPriece(player.Inventory.CubeLevel), Items.Enums.ItemUpdateType.DecreaseKinahCube))
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_NOT_ENOUGH_KINA(price));
                    return;
                }
            }
            else
            {
                if (!ItemService.DecreasedItem(player, new Regex(@"^\w+_cube_coin_\d+.*", RegexOptions.IgnoreCase), 5))
                {
                    player.SendMessage("No more expansion available", ChatType.System);
                    return;
                }
            }

            InventoryGrowth(player, player.Inventory.CubeLevel + 1);
        }
        public static void ChangeNote(PlayerObject player, string note)
        {
            if (player.PlayerTemplate.Note == note) return;

            player.PlayerTemplate.Note = note;
            player.PlayerController.OnUpdateNote(note);
            player.Friends.DoAll(f => f.Player?.PlayerController.OnFriendList());
        }
        public static void SelectPlayer(ref AionClientConnection connection, uint playerId)
        {
            var template = GetFullPlayerTemplate(playerId, connection.Account.Id);
            if (template == null || template == default)
            {
                Log.Hack(connection.GetRemoteIP() + " tries to enter world with character " + playerId + " either not existing or not on his account!");
                return;
            }

            Log.Debug("Character '" + template.Name + "' joined from the Lobby.");

            // 1. Create the player object
            connection.Player = CreatePlayer(template);

            connection.Player.PlayerController.OnPlayerSelect();
        }

        public static ICollection<PlayerObject> SearchPlayer(string name, int worldId, PlayerClass classMask, byte minLvl, byte maxLvl, bool lfg)
        {
            HashSet<PlayerObject> result = new HashSet<PlayerObject>();
            WorldService.Instance.DoAllPlayer(p =>
            {
                if (p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)) result.Add(p);
                else if (p.WorldPosition.WorldId == worldId) result.Add(p);
                else if (classMask.HasFlag(p.PlayerClass)) result.Add(p);
                else if (p.Level >= minLvl && p.Level <= maxLvl) result.Add(p);
            });
            return result;
        }
    }
}
