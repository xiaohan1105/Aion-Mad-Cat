using Common.Models.Enums;
using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Config.Model;
using GameWorldServer.Data;
using GameWorldServer.Model.Admin;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Teams.Party;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Effect;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Containers;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Containers;
using GameWorldServer.Model.Animations.Containers;
using GameWorldServer.Model.Borad;
using GameWorldServer.Model.CP.Containers;
using GameWorldServer.Model.Craft;
using GameWorldServer.Model.Friends.Containers;
using GameWorldServer.Model.Friends.Services;
using GameWorldServer.Model.Guilds;
using GameWorldServer.Model.Luna;
using GameWorldServer.Model.Mail.Containers;
using GameWorldServer.Model.Quests.Containers;
using GameWorldServer.Model.Rankings.Abyss;
using GameWorldServer.Model.Recipes.Containers;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Containers;
using GameWorldServer.Model.Stats.Containers;
using GameWorldServer.Model.Titles.Containers;
using GameWorldServer.Model.World;
using GameWorldServer.Network.Aion;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players
{
    public class PlayerObject : ACreatureObject
    {
        #region Variables
        protected PlayerFlyState m_flyState;
        protected Dictionary<StorageType, Storage> m_storages;
        protected AionClientConnection m_connection;
        protected PlayerParty m_playerParty;
        protected PlayerFriends m_friends;
        protected AbyssRank m_abyssRank;
        protected Guild m_guild;
        protected PlayerPetList m_pets;
        protected PlayerFamiliarList m_familiars;
        protected FamiliarFunction m_familiarFunction;

        protected AdminSettings m_adminSettings;
        #endregion
        #region Properties
        public AionClientConnection Connection => m_connection;
        public int AccountId => m_connection?.Account.Id ?? -1;
        public bool Online => m_connection != null;
        public bool IsAdmin => m_connection.Account.AccessLevel > 0;
        public override bool IsFlying => m_flyState == PlayerFlyState.Flying || m_flyState == PlayerFlyState.BoostFly;
        public PlayerFlyState FlyState => m_flyState;
        public Gender Gender => PlayerTemplate.Gender;
        public PlayerClass PlayerClass => PlayerTemplate.Class;
        public long Experience => PlayerTemplate.Experience;
        public long ExperienceNeed => PlayerTemplate.ExperienceNeed;
        public long ExperienceShow => PlayerTemplate.ExperienceShow;
        public long ExperienceRecoverable => PlayerTemplate.ExperienceRecoverable;
        public ushort CastingSkillId => (ushort)(PlayerController.CastingObject is SkillObject ? ((SkillObject)PlayerController.CastingObject).Template.Id : PlayerController.CastingObject is CraftingTask ? ((CraftingTask)PlayerController.CastingObject).SkillId : (ushort)0);
        public PlayerFriends Friends => m_friends;
        public PlayerParty PlayerParty { get => m_playerParty; set => m_playerParty = value; }
        public Guild Guild { get => m_guild; set { m_guild = value; if (m_guild == null || PlayerTemplate.GuildId != m_guild.Id) PlayerTemplate.GuildId = m_guild?.Id ?? null; } }
        public bool InParty => m_playerParty != null;
        public bool InAlliance => m_playerParty?.InAlliance ?? false;
        public bool IsHighdeva => Level >= 66;
        public bool IsMaxLevel => Experience >= DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(GameConfig.Instance.MaxPlayerLvl, Race);
        public int CPPoint => PlayerController.CPPoint;
        public int CPPointWithoutEstima => PlayerController.CPPointWithoutEstima;
        public AbyssRank AbyssRank => m_abyssRank;
        public IEnumerable<Storage> Storages => m_storages.Values;
        public PlayerInventory Inventory => (PlayerInventory)m_storages[StorageType.Cube];
        public PlayerEquipment Equipment => Inventory.Equipment;
        public PlayerSkillList SkillList => PlayerTemplate.SkillList;
        public PlayerCpList PlayerCpList => PlayerTemplate.PlayerCpList;
        public PlayerRecipeList RecipeList => PlayerTemplate.RecipeList;
        public PlayerQuestList QuestList => PlayerTemplate.QuestList;
        public ClientSetting ClientSetting => PlayerTemplate.ClientSetting;
        public PlayerTitles Titles => PlayerTemplate.Titles;
        public PlayerAnimations Animations => PlayerTemplate.Animations;
        public PlayerLuna Luna => PlayerTemplate.Luna;
        public PlayerBoard Board => PlayerTemplate.Board;
        public PlayerMails Mails => PlayerTemplate.Mails;
        public PlayerPetList PetList => m_pets;
        public PlayerFamiliarList FamiliarList => m_familiars;
        public FamiliarFunction FamiliarFunction => m_familiarFunction;
        public int FamiliarSkillPoint { get => PlayerTemplate.FamiliarSkillPoint; set { PlayerTemplate.FamiliarSkillPoint = value; } }
        public bool AutoFamiliarSkillCharge { get => PlayerTemplate.AutoFamiliarSkillCharge; set { PlayerTemplate.AutoFamiliarSkillCharge = value; } }
        public float DropBoostRation { get; set; }
        public PlayerStats PlayerStats => (PlayerStats)m_creatureStats;
        public PlayerAppearance Appearance => PlayerTemplate.Appearance;
        public WorldBindPosition BindPosition => PlayerTemplate.BindPosition;
        public PlayerTemplate PlayerTemplate => (PlayerTemplate)m_template;
        public PlayerController PlayerController => (PlayerController)m_controller;
        public PlayerMoveController PlayerMoveController => PlayerController.PlayerMoveController;
        public PlayerEffectController PlayerEffectController => PlayerController.PlayerEffectController;
        public PlayerAttackController PlayerAttackController => PlayerController.PlayerAttackController;
        public override WorldPosition WorldPosition { set { base.WorldPosition = value; PlayerTemplate.WorldId = value.WorldId; PlayerTemplate.X = value.X; PlayerTemplate.Y = value.Y; PlayerTemplate.Z = value.Z; PlayerTemplate.Heading = value.Heading; } }
        public AdminSettings AdminSettings => m_adminSettings;
        #endregion
        public PlayerObject(PlayerTemplate template, PlayerController controller) : base(template.Id, template, controller)
        {
            m_flyState = PlayerFlyState.Regular;

            m_creatureStats = new PlayerStats(this);

            InitStorages();

            template.SkillList.SetPlayer(this);

            template.Mails.SetPlayer(this);

            m_abyssRank = AbyssPlayerService.Instance.GetAbyssRank(ObjectId);

            m_friends = FriendService.GetPlayerFriends(this);

            m_pets = new PlayerPetList(this, template.Pets);
            m_familiars = new PlayerFamiliarList(this, template.Familiars);

            m_familiarFunction = new FamiliarFunction(template, template.FamiliarFunctionExpireTime, template.AutoFamiliarFunction);

            m_adminSettings = new AdminSettings();
        }
        internal void SetConnection(AionClientConnection connection)
        {
            if (m_connection == null) m_connection = connection;
        }
        public Storage GetStorage(StorageType storageType)
        {
            return m_storages[storageType];
        }
        public void SetFlyState(PlayerFlyState state)
        {
            m_flyState = state;
        }
        public void SendPacket(ServerPacket pkt, bool closeAfterPacket = false, int delaySec = 0)
        {
            if (delaySec > 0)//TODO Optimalization
                ThreadPoolManager.Schedule($"{pkt}_delay_{delaySec}", () => m_connection?.SendPacket(pkt, closeAfterPacket), delaySec * 1000);
            else
                m_connection?.SendPacket(pkt, closeAfterPacket);
        }
        public void SendMessage(string message, ChatType type = ChatType.Yellow)
        {
            SendPacket(new SP_Message(null, type, message));
        }
        public void ShowHtmlPage(short htmlPageId, int questId = 0, VisibleObject target = null)
        {
            SendPacket(new SP_ShowDialogWindow(target == null ? Target : target, htmlPageId, questId));
        }
        public override void SendPacketNearbyObjects(ServerPacket pkt, bool toSelf = false)
        {
            base.SendPacketNearbyObjects(pkt, toSelf);
            if (toSelf) SendPacket(pkt);
        }
        void InitStorages()
        {
            m_storages = new Dictionary<StorageType, Storage>();
            foreach (StorageType type in Enum.GetValues(typeof(StorageType)))
            {
                if (type.IsCube())
                    m_storages.TryAdd(type, new PlayerInventory(this, PlayerTemplate.Items, PlayerTemplate.StorageCubeLvl));
                else if(type.IsWarehouse())
                    m_storages.TryAdd(type, new PlayerStorage(this, PlayerTemplate.Items, type));
                else if(type.IsPetBag())
                    m_storages.TryAdd(type, new PlayerStorage(this, PlayerTemplate.Items, type));
                else if(type.IsHouseStorage())
                    m_storages.TryAdd(type, new PlayerStorage(this, PlayerTemplate.Items, type));
                else if(type.IsBroker())
                    m_storages.TryAdd(type, new PlayerStorage(this, PlayerTemplate.Items, type));
                else if(type.IsMailbox())
                    m_storages.TryAdd(type, new PlayerStorage(this, PlayerTemplate.Items, type));
            }
        }
    }
}
