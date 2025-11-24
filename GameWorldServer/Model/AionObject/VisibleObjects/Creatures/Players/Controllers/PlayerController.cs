using Common.Models.Colors;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Abyss.Services;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Actions;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.Teams.Party.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Transform;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Effect;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets;
using GameWorldServer.Model.AionObject.VisibleObjects.Rides.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources;
using GameWorldServer.Model.AionObject.VisibleObjects.Static;
using GameWorldServer.Model.Animations;
using GameWorldServer.Model.Animations.Enums;
using GameWorldServer.Model.Broker;
using GameWorldServer.Model.Broker.Enums;
using GameWorldServer.Model.Broker.Services;
using GameWorldServer.Model.CP;
using GameWorldServer.Model.CP.Services;
using GameWorldServer.Model.Craft;
using GameWorldServer.Model.Enums;
using GameWorldServer.Model.Friends;
using GameWorldServer.Model.Friends.Enums;
using GameWorldServer.Model.Luna;
using GameWorldServer.Model.Mail;
using GameWorldServer.Model.Mail.Enums;
using GameWorldServer.Model.Quests.Engines;
using GameWorldServer.Model.Quests.Services;
using GameWorldServer.Model.Recipes;
using GameWorldServer.Model.Requests;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Titles;
using GameWorldServer.Model.World;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Network.Aion.Services;
using GameWorldServer.Tasks.Manager;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers
{
    public class PlayerController : ACreatureController
    {
        #region Variables
        protected RobotTemplate m_robotTemplate;
        #region Ride
        protected RideTemplate m_rideTemplate;
        protected bool m_sprinting;
        protected ActionObserver m_rideAbnormalObserver;
        protected ActionObserver m_rideAttackObserver;
        #endregion
        protected NpcObject m_postman;
        protected SummonObject m_summon;
        protected PetObject m_pet;
        protected PetObject m_lastPet;
        protected ReviveState m_reviveState;
        #region Requests
        protected ConcurrentDictionary<int, ARequestResponseHandler> m_requests;
        #endregion

        protected int m_cPPoint;
        #endregion
        #region Properties
        public PlayerObject Player => (PlayerObject)m_owner;
        public PlayerMoveController PlayerMoveController => (PlayerMoveController)m_moveController;
        public PlayerEffectController PlayerEffectController => (PlayerEffectController)m_effectController;
        public PlayerAttackController PlayerAttackController => (PlayerAttackController)m_attackController;
        public bool RideInRobot => m_robotTemplate != null;
        public int RideRobotId => m_robotTemplate?.Id ?? 0;
        public bool OnRide => m_rideTemplate != null;
        public RideTemplate RideTemplate => m_rideTemplate;
        public int RideId => m_rideTemplate?.Id ?? 0;
        public bool Sprinting => m_sprinting;
        public ReviveState ReviveState => m_reviveState;
        public SummonObject Summon => m_summon;
        public PetObject Pet => m_pet;
        public int CPPoint { get => m_cPPoint + Player.Equipment.EstimaPoint; set => m_cPPoint = value; }
        public int CPPointWithoutEstima { get => m_cPPoint; set => m_cPPoint = value; }
        #endregion
        public PlayerController() : base(new VisibleNearbyList(), new PlayerMoveController(), new PlayerEffectController(), new PlayerAttackController(), new CreatureTransformController(), new PlayerAi())
        {
            m_requests = new ConcurrentDictionary<int, ARequestResponseHandler>();

            m_rideAbnormalObserver = ActionObserver.CreateAbnormalStatusSettedAction(a => { if (AbnormalState.DismoutRide.HasFlag(a)) LeaveRide(); });

            m_rideAttackObserver = ActionObserver.CreateAttackedAction(c => { if (Utility.Probability(20)) LeaveRide(); });

            m_observerController.AddObserver(ActionObserver.CreateMoveAction(() =>
            {
                foreach (var request in m_requests)
                {
                    if (!request.Value.Moveable)
                    {
                        request.Value.Handle(Player, false);
                        m_requests.TryRemove(request.Key, out _);
                    }
                }
            }));
        }
        #region Events
        public void OnPlayerSelect()
        {
            var player = Player;
            
            WorldService.Instance.StoreObject(player);

            player.SendPacket(new SP_FastTrack(true, 0, 1));

            CPService.InitializeCPs(player);//Calc skill enchant lvls

            OnChangeBindPosition();

            player.SendPacket(SP_SkillList.CreateLogin(player.SkillList));

            var compQuests = player.QuestList.CompletedQuest;
            for (byte i = 0; i <= compQuests.Count() / 673; i++)
            {
                player.SendPacket(new SP_CompletedQuests(i, compQuests.Skip(i * 673).Take(673)));
            }
            var uncompQuests = player.QuestList.UncompletedQuest;
            for (byte i = 0; i <= uncompQuests.Count() / 673; i++)
            {
                player.SendPacket(new SP_UncompletedQuests(i, uncompQuests.Skip(i * 673).Take(673)));
            }

            player.PlayerController.UpdateWorldQuests();

            SkillService.InitializeStigmas(player);

            player.Titles.InitializeActiveTitle(player.PlayerTemplate.NameTitle, player.PlayerTemplate.BonusTitle);

            if (player.Level == 1)
            {
                player.SendPacket(new SP_TitleInfo(2, player.Titles));
                player.SendPacket(new SP_TitleInfo(7, player.Titles));
            }
            else
            {
                player.SendPacket(new SP_TitleInfo(1, player.Titles));
                player.SendPacket(new SP_TitleInfo(6, player.Titles));
            }

            player.SendPacket(SP_SkinSkillList.CreateLogin(player.SkillList.SkinSkillList.SkinSkills));

            player.SendPacket(new SP_SkillCooltime(true));

            player.SendPacket(SP_Animations.CreateLogin());

            player.SendPacket(new SP_MonsterBook());

            player.SendPacket(new SP_EnterWorldAccepted());
            player.SendPacket(new SP_AfterTime());

            byte[] uiSetting = player.ClientSetting.UiSetting;
            byte[] shortcuts = player.ClientSetting.Shortcuts;
            byte[] houseBuddies = player.ClientSetting.HouseBuddies;
            if (uiSetting != null)
                player.SendPacket(new SP_ClientSettings(uiSetting, 0));
            if (shortcuts != null)
                player.SendPacket(new SP_ClientSettings(shortcuts, 1));
            if (houseBuddies != null)
                player.SendPacket(new SP_ClientSettings(houseBuddies, 2));

            byte cubeLevel = player.Inventory.CubeLevel;
            List<ItemObject> Inventory = new List<ItemObject>(player.Inventory.Items);
            if (Inventory.Count > 0)
            {
                Inventory.Sort();
                for (int i = 0; i < Inventory.Count; i += 10)
                {
                    player.SendPacket(new SP_InventoryContents(i == 0, Inventory.Skip(i).Take(10), cubeLevel));
                }
            }

            player.SendPacket(new SP_InventoryContents());

            player.SendPacket(new SP_ChannelInfo());

            if (player.IsHighdeva)
                UpdateCpPoint();

            player.SendPacket(new SP_PlayerLocation(player));

            player.SendPacket(SP_LunaInfo.CreateLunaUnk(7));
            player.SendPacket(SP_LunaInfo.CreateLunaCraftTable());
            player.SendPacket(SP_LunaInfo.CreateLunaCraftTable(true));

            OnUpdateLunaPoint();
            OnUpdateLunaConsume();
            OnUpdateLunaKeys();
            player.SendPacket(SP_LunaInfo.CreateLunaUnk(9));
            OnUpdateLunaCosts(player.Luna.GetCost(46));

            OnUpdateGameTime();

            player.SendPacket(new SP_TitleInfo(0, player.Titles));

            ItemService.SendFullWarehouseContents(player);

            player.SendPacket(InfluenceService.Instance.InfluencePacket);

            player.SendPacket(new SP_AbyssInfos());

            player.SendPacket(new SP_Unk127());

            player.SendPacket(new SP_Prices(PricesService.Instance.GetPriceRate(player.Race), PricesService.Instance.GlobalPricesRate, PricesService.Instance.GetTaxRate(player.Race)));

            player.SendPacket(new SP_Unk_A5(1));
            player.SendPacket(new SP_Unk_A5(0));

            player.SendPacket(new SP_FriendList());
            player.SendPacket(new SP_BlockList());

            if (player.PetList.Pets.Count() > 0)
            {
                player.SendPacket(SP_Pet.CreateLogin(player.PetList.Pets));
            }

            if (player.FamiliarList.Familiars.Count() > 0)
            {
                for (int i = 0; i < Inventory.Count; i += 133)
                {
                    player.SendPacket(SP_Familiars.CreateFamiliarTable(player.FamiliarList.Familiars.Skip(i).Take(133), i != 0));
                }
            }
            OnUpdateFamiliarFunctionTime();
            OnUpdateFamiliarSkillPoint();
            OnUpdateAutoFamiliarFunctionTime();

            player.SendPacket(new SP_Unk_7E(0));
            player.SendPacket(new SP_Unk_7E(1));

            //Rank update before enter world (Skills add or remove from skills list)
            OnUpdateAbyssPoints();
            OnUpdateAbyssRankLimits();

            player.SendPacket(new SP_PlayerStats());

            OnUpdateBoard();

            var selledKinah = BrokerService.Instance.GetTotalSelledKinah(player.ObjectId);
            if (selledKinah > 0)
                player.SendPacket(SP_BrokerInfo.CreateShowSelledIcon(selledKinah));

            player.SendPacket(new SP_Unk_106());

            player.Guild?.OnLoginPlayer(player);

            PlayerPartyService.LoginPlayer(player);

            player.SendPacket(new SP_PlayerStats());

            player.PlayerTemplate.LastOnlineTime = DateTime.Now;

            PlayerStoreTaskManager.Instance.Add(player);
        }

        public void OnLogout(bool characterSelect)
        {
            Player.PlayerTemplate.LastOnlineTime = DateTime.Now;
            PlayerPartyService.LogoutPlayer(Player);

            if (characterSelect)
            {
                Player.SendPacket(new SP_WorldQuit(false), true);
            }
            else
            {
                Player.SendPacket(new SP_WorldQuit());
                NetworkService.Instance.LogoutAccount(Player.AccountId);
            }

            Player.Guild?.OnLogoutPlayer(Player);

            Delete();

            Player.Connection.Player = null;

            PlayerStoreTaskManager.Instance.Remove(Player);
            PlayerService.StorePlayer(Player);
        }

        public override void OnSeeObject(VisibleObject seeingObject)
        {
            if (seeingObject is PlayerObject)
            {
                var seeingPlayer = (PlayerObject)seeingObject;
                Player.SendPacket(new SP_PlayerDetails(seeingPlayer));
                Player.SendPacket(SP_Animations.CreateActiveAnimations(seeingPlayer));

                if (seeingPlayer.TransformController.IsTransformed)
                    Player.SendPacket(new SP_Transform(seeingPlayer));

                if (seeingPlayer.PlayerController.OnRide)
                    Player.SendPacket(new SP_Emotion(seeingPlayer, EmotionType.Ride, seeingPlayer.PlayerController.RideId));
                
                if (seeingPlayer.PetList.ActivePet != null)
                    Player.SendPacket(SP_Pet.CreateSpawn(seeingPlayer.PetList.ActivePet));

                if (seeingPlayer.FamiliarList.ActiveFailiar != null)
                    Player.PlayerController.OnSpawnFamiliar(seeingPlayer.FamiliarList.ActiveFailiar);

                Player.SendPacket(new SP_AbnormalEffects(seeingPlayer));
            }
            else if (seeingObject is NpcObject)
            {
                Player.SendPacket(new SP_NpcDetails(seeingObject as NpcObject));
            }
            else if (seeingObject is SummonObject)
            {
                Player.SendPacket(new SP_NpcDetails(seeingObject as SummonObject));
            }
            else if (seeingObject is AStaticObject)
            {
                Player.SendPacket(new SP_StaticObjectDetails(seeingObject as AStaticObject));
            }
            else if (seeingObject is PetObject)
            {
                Player.SendPacket(SP_Pet.CreateSpawn(seeingObject as PetObject));
            }
        }

        public override void OnLostSeeObject(VisibleObject lostedSeeingObject)
        {
            base.OnLostSeeObject(lostedSeeingObject);

            if (lostedSeeingObject is PetObject)
                Player.SendPacket(SP_Pet.CreateDismiss(lostedSeeingObject as PetObject));
            else
                Player.SendPacket(new SP_DespawnObject(lostedSeeingObject));

            if (lostedSeeingObject is PlayerObject)
            {
                var lostedSeeingPlayer = (PlayerObject)lostedSeeingObject;
                if (lostedSeeingPlayer.FamiliarList.ActiveFailiar != null)
                    Player.PlayerController.OnSpawnFamiliar(lostedSeeingPlayer.FamiliarList.ActiveFailiar);
            }
        }
        
        public override void OnAfterSpawn()
        {
            base.OnAfterSpawn();
        }

        public override void OnBeforeSpawn()
        {
            base.OnBeforeSpawn();
        }

        public override void OnRespawn()
        {

        }
        public void OnDespawnSummon()
        {
            switch (m_summon.SummonController.UnsummonType)
            {
                case UnsummonType.Distance:
                case UnsummonType.Command:
                case UnsummonType.Unspecifid:
                    Player.SendPacket(SP_SystemMessage.STR_SKILL_SUMMON_UNSUMMONED(m_summon.NameId));
                    Player.SendPacket(new SP_RemoveSummon(m_summon));
                    Player.SendPacket(new SP_RemoveSummonPanel());
                    m_summon = null;
                    break;
            }
        }
        public void OnUpdateGameTime()
        {
            Player.SendPacket(new SP_AtreiaClock());
        }
        public void OnSpawnSummon(SummonObject summon)
        {
            m_summon = summon;
            Player.SendPacket(new SP_SummonPanel(m_summon));
        }
        public void OnSpawnPet(PetObject pet)
        {
            m_lastPet = m_pet = pet;
        }
        public void OnDespawnPet(PetObject pet)
        {
            m_pet = null;
        }
        public override void OnDie(ACreatureObject killer)
        {
            OnDie(killer, true);
        }
        public void OnDie(ACreatureObject killer, bool sendPacket)
        {
            base.OnDie(killer);

            Summon?.ChangeMode(SummonMode.Release, UnsummonType.Unspecifid);

            Player.UnSetState(CreatureState.Resting);
            Player.UnSetState(CreatureState.FloatingCorpse);

            Player.UnSetState(CreatureState.Flying);
            Player.UnSetState(CreatureState.Gliding);

            Player.SetFlyState(PlayerFlyState.Regular);

            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Death, MotionType.None, m_owner == killer ? 0 : killer.ObjectId), true);

            if (sendPacket)
            {
                Player.SendPacket(new SP_Death(true, true, 0, 0, false));
            }
            if (m_owner == killer)
            {
                DisplaySystemMessage(SP_SystemMessage.STR_MSG_COMBAT_MY_DEATH);
            }
            else if (killer != null)
            {
                DisplaySystemMessage(SP_SystemMessage.STR_MSG_COMBAT_MY_DEATH_TO_B(killer.Name));
            }
            if (killer is NpcObject killerNpc)
            {
                Player.PlayerStats.ReductDamagePoint(killerNpc.NpcTemplate.DamagePointReduce);
            }
        }
        public void OnResurrect(string name, ushort skillId)
        {
            Player.SendPacket(new SP_Resurrect(name, skillId));

        }
        public void OnRevive()
        {
            PlayerMoveController.StopFalling();
            AttackController.ClearAggroList();

            m_owner.NearbyList.DoOnAllCreatures((c) =>
            {
                if (c.Target == m_owner) c.CreatureController.ChangeTarget(null);
            });
            m_owner.ObserverController.NotifyReviveObservers();

            Player.PlayerStats.TriggerFlyPointRestore();
            Player.PlayerStats.RestoreHealthPoint();
            Player.PlayerStats.RestoreManaPoint();

            if (m_reviveState.HasFlag(ReviveState.Flying))
            {
                Player.UnSetState(CreatureState.FloatingCorpse);
                Player.SetState(CreatureState.Flying);
            }
            else
            {
                Player.UnSetState(CreatureState.Dead);
            }
            Player.SetState(CreatureState.Active);
            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Resurrect), true);
            DisplaySystemMessage(SP_SystemMessage.STR_REBIRTH_MASSAGE_ME);

            if (m_reviveState.HasFlag(ReviveState.Flying))
            {
                PlayerMoveController.StartFly();
            }

            Player.SendPacket(new SP_PlayerStats());

            UpdateReviveState();
        }
        public override void OnEnterLevel()
        {
            Player.SendPacket(new SP_PlayerDetails(Player));
            Player.SendPacket(SP_Animations.CreateActiveAnimations(Player));
            UpdateWorldQuests();
            Player.SendPacket(new SP_AbnormalState(Player));
            Player.PetList.ActivePet?.PetController.OnEnterLevel();
            Player.FamiliarList.ActiveFailiar?.FamiliarController.OnEnterLevel();
            Player.PlayerController.Summon?.SummonController.OnEnterLevel();
            m_transformController.OnEnterLevel();
            AbyssService.Instance.OnEnterLevel(Player);
            base.OnEnterLevel();
        }
        public override void OnChangeTarget()
        {
            Player.SendPacket(new SP_TargetSelected(Player));
            m_owner.SendPacketNearbyObjects(new SP_TargetUpdate(m_owner));
        }
        public void OnUpdateStat()
        {
            Player.SendPacket(new SP_PlayerStats());
        }
        public void OnMessage(CreatureMessage message)
        {
            if (message.MessagePacket != null)
                Player.SendPacket(message.MessagePacket);
        }
        public void OnChangeExp()
        {
            Player.SendPacket(new SP_StatUpdateExperiencePoint());
        }
        public void OnAddExp(long exp, RewardType rewardType = RewardType.None, int nameId = 0)
        {
            if (rewardType != RewardType.None)
            {
                switch (rewardType)
                {
                    case RewardType.QuestExp:
                        if (nameId == 0)
                        {
                            DisplaySystemMessage(SP_SystemMessage.STR_GET_EXP2(exp));
                        }
                        else
                        {
                            DisplaySystemMessage(SP_SystemMessage.STR_GET_EXP_DESC(nameId, exp));
                        }
                        break;
                    case RewardType.HuntingExp:
                    case RewardType.GroupHuntingExp:
                    case RewardType.CraftExp:
                    case RewardType.GatheringExp:
                        if (nameId == 0)
                        {
                            DisplaySystemMessage(SP_SystemMessage.STR_GET_EXP2(exp));
                        }
                        else
                        {
                            DisplaySystemMessage(SP_SystemMessage.STR_GET_EXP_DESC(nameId, exp));
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        public void OnUpdateNote(string note)
        {
            Player.SendPacket(new SP_PlayerNoteUpdate(Player.ObjectId, note));
        }

        public void OnUpdatePlayerInfo()
        {
            Player.SendPacket(new SP_PlayerDetails(Player));
        }
        public void OnUpdateAppearance()
        {
            m_owner.SendPacketNearbyObjects(new SP_UpdatePlayerAppearance(Player), true);
        }
        public void OnUpdatePlayerLevel(PlayerLevelChangeType changeType)
        {
            m_owner.SendPacketNearbyObjects(new SP_PlayerLevelUpdate(Player, changeType), true);
        }
        public void OnEquipItem(ItemObject itemObject, bool updateAppearance = true, bool statsPack = false)
        {
            Player.SendPacket(new SP_InventoryUpdateItem(itemObject, ItemUpdateType.EquipUnequip));
            if (!itemObject.EquipSlot.IsStigma() && !itemObject.EquipSlot.IsEstima())
                itemObject.ApplyBonus(Player);
            if (!itemObject.EquipSlot.IsStigma() && !itemObject.EquipSlot.IsEstima() && statsPack)
                Player.PlayerStats.UpdateStatInfo();
            if (!itemObject.EquipSlot.IsStigma() && !itemObject.EquipSlot.IsEstima() && updateAppearance)
                OnUpdateAppearance();

            SkillService.AddNewItemSkill(Player, itemObject);

            if (itemObject.EquipSlot.IsStigma())
            {
                SkillService.AddStigmaSkills(Player, itemObject);
            }
            if (itemObject.EquipSlot.IsEstima())
            {
                OnUpdateCpPoint();
            }

            Player.ObserverController.NotifyEquipObservers(Player, itemObject);
        }

        public void OnUnEquipItem(ItemObject itemObject, EquipmentSlot oldSlot, bool updateAppearance = true, bool statsPack = false)
        {
            Player.SendPacket(new SP_InventoryUpdateItem(itemObject, ItemUpdateType.EquipUnequip));
            itemObject.UnapplyBonus(Player);
            if (!oldSlot.IsStigma() && statsPack)
                Player.PlayerStats.UpdateStatInfo();
            if (!oldSlot.IsStigma() && updateAppearance)
                OnUpdateAppearance();

            if (itemObject.ModelTemplate.SkinSkill != null)
            {
                SkillService.RemoveSkill(Player, itemObject.ModelTemplate.SkinSkill);
            }

            if (oldSlot.IsStigma())
            {
                SkillService.RemoveStigmaSkill(Player, itemObject, oldSlot);
            }

            if (oldSlot.IsEstima())
            {
                OnUpdateCpPoint();
            }

            Player.ObserverController.NotifyUnEquipObservers(Player, itemObject);
        }
        public void OnNewSkill(PlayerSkill newSkill, int messageId = 0)
        {
            Player.SendPacket(SP_SkillList.CreateAddNewSkill(newSkill, messageId));
        }
        public void OnNewStigmaSkills(List<PlayerStigmaSkill> skills, bool showMsg = true)
        {
            Player.SendPacket(SP_SkillList.CreateAddNewStigmaSkills(skills, showMsg));
        }
        public void OnNewVisionSkills(List<PlayerStigmaSkill> skills, bool showMsg = true)
        {
            Player.SendPacket(SP_SkillList.CreateAddNewVisionSkills(skills, showMsg));
        }
        public void OnUpdateSkill(PlayerSkill updateSkill, int messageId = 0)
        {
            Player.SendPacket(SP_SkillList.CreateAddNewSkill(updateSkill, messageId));
        }
        public void OnUpdateSkills(IEnumerable<PlayerSkill> updateSkills, int messageId = 0)
        {
            Player.SendPacket(SP_SkillList.CreateUpdateSkills(updateSkills, messageId));
        }
        public void OnRemoveSkill(PlayerSkill removedSkill)
        {
            if (removedSkill != null)
                Player.SendPacket(new SP_SkillRemove(removedSkill));
        }
        public override void OnHyperlinkClick(PlayerObject player, short hyperLinkId, int questId)
        {
            if (!DataManager.Instance.HyperLinks.Contains(hyperLinkId)) return;

            var link = DataManager.Instance.HyperLinks[hyperLinkId];

            if (!QuestEngine.Instance.OnHyperlinkClicked(player, link, questId))
            {
                //TODO
            }
        }
        public void OnUsedItem(ItemUseEnv itemUseEnv)
        {
            if (itemUseEnv.UsingItem.Template.UseDelayTypeId != 0)
                Player.SendPacket(new SP_ItemUseDelay(Player.Inventory.ItemDelays));

            QuestEngine.Instance.OnUseItem(itemUseEnv.Player, itemUseEnv.UsingItem);
        }
        public void OnNewItem(ItemObject newItem, NewItemType newItemType, StorageType storageType = StorageType.Cube)
        {
            OnNewItems(new ItemObject[] { newItem }, newItemType, storageType);
        }
        public void OnNewItems(IEnumerable<ItemObject> newItems, NewItemType newItemType, StorageType storageType = StorageType.Cube)
        {
            if (storageType == StorageType.Cube)
                Player.SendPacket(new SP_InventoryNewItems(newItems, newItemType));
            else
                Player.SendPacket(new SP_WarehouseAddItems(newItems, storageType, newItemType));
        }
        public void OnUpdateItem(ItemObject item, ItemUpdateType updateType, StorageType storageType = StorageType.Cube)
        {
            if (storageType == StorageType.Cube)
                Player.SendPacket(new SP_InventoryUpdateItem(item, updateType));
            else
                Player.SendPacket(new SP_WarehouseUpdateItem(item, storageType, updateType));
        }
        public void OnRemoveItem(ItemObject item, ItemRemoveType removeType, StorageType storageType = StorageType.Cube)
        {
            if (storageType == StorageType.Cube)
                Player.SendPacket(new SP_InventoryRemoveItem(item, removeType));
            else
                Player.SendPacket(new SP_WarehouseRemoveItem(item, storageType, removeType));
        }
        public void OnUpdateStorage(Storage storage)
        {
            Player.SendPacket(new SP_StorageSizeUpdate(storage));
        }
        public void OnUpdateSummon()
        {
            Player.SendPacket(new SP_UpdateSummon(m_summon));
        }
        public override void OnCasting(ICasteable casteable)
        {
            base.OnCasting(casteable);
            if (casteable is ItemUseEnv)
            {
                m_owner.SendPacketNearbyObjects(new SP_ItemCast(casteable as ItemUseEnv), true);
            }
        }
        public override void OnCancelCasting(ICasteable casteable)
        {
            base.OnCancelCasting(casteable);
            if (casteable is ItemUseEnv)
            {
                m_owner.SendPacketNearbyObjects(new SP_ItemCast(casteable as ItemUseEnv), true);
            }
        }
        public override void OnEndCasting(ICasteable casteable)
        {
            base.OnEndCasting(casteable);
            if (casteable is ItemUseEnv)
            {
                m_owner.SendPacketNearbyObjects(new SP_ItemCast(casteable as ItemUseEnv), true);
            }
        }
        private void OnRequest(int messageId, ARequestResponseHandler handler, int range, params object[] @params)
        {
            Player.SendPacket(new SP_QuestionDialog(messageId, handler.Requester, range, @params));
        }
        public void OnRemovedSkillCooltimes()
        {
            Player.SendPacket(new SP_SkillCooltime());
        }
        public void OnToggleSkillUse(SkillTemplate skillTemplate, bool active)
        {
            Player.SendPacket(new SP_ToggleSkillActivation(skillTemplate, active));
        }
        private void OnRideRobot()
        {
            m_owner.SendPacketNearbyObjects(new SP_RideRobot(Player), true);
        }
        private void OnRideMount()
        {
            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Emote_Start2), true);
            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Ride, m_rideTemplate.Id), true);
        }
        private void OnLeaveRideMount()
        {
            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Emote_Start2), true);
            m_owner.SendPacketNearbyObjects(new SP_Emotion(Player, EmotionType.Ride_End), true);
        }
        public void OnUpdateCraft(int messageId = 0)
        {
            if (m_castingObject is CraftingTask)
            {
                Player.SendPacket(new SP_CraftUpdate(m_castingObject as CraftingTask, messageId));
            }
        }
        public void OnUpdateCraftAnimation(byte action)
        {
            if (m_castingObject is CraftingTask)
            {
                m_owner.SendPacketNearbyObjects(new SP_CraftAnimation(Player, action), true);
            }
        }
        public void OnUpdateGathering(int messageId = 0)
        {
            if (m_castingObject is GatheringTask)
            {
                Player.SendPacket(new SP_GatheringUpdate(m_castingObject as GatheringTask, messageId));
            }
        }
        public void OnUpdateGatherAnimation(byte action)
        {
            if (m_castingObject is GatheringTask)
            {
                m_owner.SendPacketNearbyObjects(new SP_GatherAnimation(Player, action), true);
            }
        }
        private void OnChangeBonusTitle()
        {
            Player.SendPacket(new SP_TitleInfo(6, Player.Titles));
        }
        private void OnChangeNameTitle()
        {
            Player.SendPacket(new SP_TitleInfo(1, Player.Titles));
            m_owner.SendPacketNearbyObjects(new SP_TitleInfo(3, Player.Titles), true);
        }
        public void OnUpdateTitles()
        {
            Player.SendPacket(new SP_TitleInfo(0, Player.Titles));
        }
        public void OnUpdateCostumSettings()
        {
            m_owner.SendPacketNearbyObjects(new SP_CostumSettings(Player), true);
        }
        public void OnAddPet(PetObject newPet)
        {
            Player.SendPacket(SP_Pet.CreateAdopt(newPet));
        }

        public void OnRemovedPet(PetObject petObject)
        {
            Player.SendPacket(SP_Pet.CreateSurrender(petObject));
        }
        private void OnShowRequstedBrokerItems(BrokerPlayer items)
        {
            Player.SendPacket(SP_BrokerInfo.CreateSearch(items));
        }
        public void OnRegistedBrokerItem(BrokerItem brokerItem, int itemCount)
        {
            Player.SendPacket(SP_BrokerInfo.CreateRegistedItem(brokerItem, (byte)itemCount));
        }
        public void OnSelledItems(long totalKinah)
        {
            Player.SendPacket(SP_BrokerInfo.CreateShowSelledIcon(totalKinah));
        }
        private void OnShowAddItemDialog(uint itemObjId, long avgPrice, long minPrice, long maxPrice)
        {
            Player.SendPacket(SP_BrokerInfo.CreateAddItemDialog(itemObjId, avgPrice, minPrice, maxPrice));
        }
        private void OnShowRegistedItems(IEnumerable<BrokerItem> items)
        {
            Player.SendPacket(SP_BrokerInfo.CreateRegistedItems(items));
        }
        private void OnShowSelledItems(IEnumerable<BrokerItem> items, long selledKinah)
        {
            Player.SendPacket(SP_BrokerInfo.CreateShowSelledItems(items, selledKinah));
        }
        private void OnUnshowSelledIcon()
        {
            Player.SendPacket(SP_BrokerInfo.CreateUnshowSelledIcon());
        }
        private void OnDisplayBrokerMessage(BrokerMessage message)
        {
            Player.SendPacket(SP_BrokerInfo.CreateMessage(message));
        }
        private void OnUpdateCpPoint()
        {
            Player.SendPacket(new SP_CreationPoints());
        }
        public void OnApplyCpPoints(UseCp[] cps)
        {
            Player.SendPacket(new SP_CreationPointsApply(cps));
        }
        public void OnApplyCpPointsReset()
        {
            Player.SendPacket(new SP_CreationPointsApply(true));
        }
        private void OnChangeBindPosition()
        {
            Player.SendPacket(new SP_BindPosition());
        }
        public void OnAddAnimation(PlayerAnimation newAnim)
        {
            Player.SendPacket(SP_Animations.CreateAddAnimation(newAnim));
        }
        public void OnRemoveAnimation(PlayerAnimation removedAnim)
        {
            Player.SendPacket(SP_Animations.CreateRemoveAnimation(removedAnim));
        }
        public void OnUpdateActiveAnimation()
        {
            m_owner.SendPacketNearbyObjects(SP_Animations.CreateActiveAnimations(Player), true);
        }
        public void OnSetActiveAnimation(PlayerAnimation anim, AnimType type)
        {
            Player.SendPacket(SP_Animations.CreateSetActiveAnimation(anim, type));
        }
        public void OnAddFamiliar(FamiliarObject newFamiliar, NewFamiliarType newFamiliarType)
        {
            Player.SendPacket(SP_Familiars.CreateNewFamiliar(newFamiliar, newFamiliarType));//TODO Quest Observer
        }

        public void OnRemovedFamiliar(FamiliarObject familiarObject, bool isMaterial)
        {
            Player.SendPacket(SP_Familiars.CreateRemoveFamiliar(familiarObject, isMaterial));
        }
        public void OnRenameFamiliar(FamiliarObject familiarObject)
        {
            Player.SendPacket(SP_Familiars.CreateRenameFamiliar(familiarObject));
        }
        public void OnLockFamiliar(FamiliarObject familiarObject)
        {
            Player.SendPacket(SP_Familiars.CreateLockFamiliar(familiarObject));
        }
        public void OnSpawnFamiliar(FamiliarObject familiar)
        {
            Player.SendPacket(SP_Familiars.CreateSpawnFamiliar(familiar));
        }
        public void OnSpawnActiveFamiliar()
        {
            if (Player.FamiliarList.ActiveFailiar == null) return;
            m_owner.SendPacketNearbyObjects(SP_Familiars.CreateSpawnFamiliar(Player.FamiliarList.ActiveFailiar), true);
        }
        public void OnDespawnFamiliar(FamiliarObject familiar)
        {
            Player.SendPacket(SP_Familiars.CreateDespawnFamiliar(familiar));
        }
        public void OnDespawnActiveFamiliar()
        {
            if (Player.FamiliarList.ActiveFailiar == null) return;
            m_owner.SendPacketNearbyObjects(SP_Familiars.CreateDespawnFamiliar(Player.FamiliarList.ActiveFailiar), true);
        }
        public void OnUpdateFamiliarGrowthPoint(FamiliarObject familiar)
        {
            Player.SendPacket(SP_Familiars.CreateUpdateFamiliarGrowth(familiar));
        }
        public void OnUpdatedFamiliarTemplate(FamiliarObject familiar)
        {
            Player.SendPacket(SP_Familiars.CreateUpdateFamiliarTemplate(familiar));
        }
        public void OnUpdateFamiliarFunctionTime()
        {
            Player.SendPacket(SP_Familiars.CreateFunctionTime());
        }
        public void OnUpdateAutoFamiliarFunctionTime()
        {
            Player.SendPacket(SP_Familiars.CreateAutoFunctionUpdate());
        }
        public void OnUpdateFamiliarSkillPoint()
        {
            Player.SendPacket(SP_Familiars.CreateSkillPointUpdate());
        }
        public void OnNewRecipe(PlayerRecipe newRecipe)
        {
            Player.SendPacket(new SP_AddRecipe(newRecipe));
        }
        public void OnRemoveRecipe(PlayerRecipe recipe)
        {
            Player.SendPacket(new SP_RemoveRecipe(recipe));
        }
        public void OnUpdateSkinSkills(params PlayerSkinSkill[] skins)
        {
            Player.SendPacket(SP_SkinSkillList.CreateUpdates(skins));
        }
        public void OnUpdateLunaPoint()
        {
            Player.SendPacket(SP_LunaInfo.CreateLunaPointUpdate());
        }
        public void OnUpdateLunaKeys()
        {
            Player.SendPacket(SP_LunaInfo.CreateLunaKeysUpdate());
        }
        public void OnUpdateLunaConsume()
        {
            Player.SendPacket(SP_LunaInfo.CreateLunaPointUpdate());
        }
        public void OnUpdateLunaCosts(params PlayerLunaCost[] lunaCost)
        {
            if (lunaCost.Any(c => c == null)) return;
            Player.SendPacket(SP_LunaInfo.CreateLunaCostUpdate(lunaCost));
        }
        public void OnBuyLunaCraftMaterials()
        {
            Player.SendPacket(SP_LunaSystem.CreateBuyMaterials());
        }
        public void OnUpdateLunaCraft(int productId, int productQuantity, bool success)
        {
            Player.SendPacket(SP_LunaSystem.CreateCraftInfo(success));
            Player.SendPacket(SP_LunaSystem.CreateCraftItemInfo(productId, productQuantity, success));
        }
        public void OnUpdateLunaWardrobeSlots()
        {
            Player.SendPacket(SP_LunaSystem.CreateWardrobeSlots());
        }
        public void OnUpdateLunaWardrobeItems()
        {
            Player.SendPacket(SP_LunaSystem.CreateWardrobeItems());
        }
        public void OnUpdateLunaWardrobeItem(int itemId, byte slot, bool apply)
        {
            Player.SendPacket(SP_LunaSystem.CreateWardrobeItem(itemId, slot, apply));
        }
        public void OnMails(bool express)
        {
            Player.SendPacket(SP_PlayerMails.CreateMailBoxInfo(express));
        }
        public void OnNewMail()
        {
            Player.SendPacket(SP_PlayerMails.CreateMailState());
        }
        public void OnReadMail(PlayerMail letter)
        {
            Player.SendPacket(SP_PlayerMails.CreateReadMail(letter));
        }
        public void OnGotAttachmentsFromMail(uint letterId)
        {
            Player.SendPacket(SP_PlayerMails.CreateGetMailAttachments(letterId, MailAttachmentType.All));
        }
        public void OnGotKinahFromMail(uint letterId)
        {
            Player.SendPacket(SP_PlayerMails.CreateGetMailAttachments(letterId, MailAttachmentType.OnlyKinah));
        }
        public void OnGotAbyssPointFromMail(uint letterId)
        {
            Player.SendPacket(SP_PlayerMails.CreateGetMailAttachments(letterId, MailAttachmentType.OnlyAbyssPoint));
        }
        public void OnRemovedMails()
        {
            Player.SendPacket(SP_PlayerMails.CreateRemovedMails());
        }
        public void OnUpdateAbyssPoints()
        {
            Player.SendPacket(new SP_AbyssRank());
        }
        public void OnUpdateAbyssRank()
        {
            m_owner.SendPacketNearbyObjects(SP_AbyssRankUpdate.CreateRankUpdate(Player.AbyssRank));//TODO Rank limits items check
            //TODO Abyss skills check
        }
        public void OnUpdateAbyssRankLimits()
        {
            Player.SendPacket(AbyssPlayerService.Instance.GetLimitPacket(Player.Race));
        }
        public void OnFriendList()
        {
            Player.SendPacket(new SP_FriendList());
        }
        public void OnFriendStatus(FriendStatus status)
        {
            Player.SendPacket(new SP_FriendStatus(status));
        }
        public void OnChangeFriendStatus(FriendStatus prevStatus, FriendStatus status, uint friendId)
        {
            var friend = Player.Friends[friendId];
            if (friend == null) return;

            OnFriendUpdate(friend);

            if (prevStatus == FriendStatus.Offline && status == FriendStatus.Online)
            {
                OnFriendNotify(friend.Name, FriendNotify.Login);
                DisplaySystemMessage(SP_SystemMessage.STR_BUDDYLIST_BUDDY_LOGON(friend.Name));
            }
            else if (status == FriendStatus.Offline)
            {
                OnFriendNotify(friend.Name, FriendNotify.Logout);
            }
        }
        public void OnFriendUpdate(PlayerFriend friend)
        {
            Player.SendPacket(new SP_FriendUpdate(friend));
        }
        public void OnFriendNotify(string name, FriendNotify notify)
        {
            Player.SendPacket(new SP_FriendNotify(name, notify));
        }
        public void OnSearchPlayers(ICollection<PlayerObject> result)
        {
            Player.SendPacket(new SP_SearchPlayer(result));
        }
        public void OnDisassemblySetList(ItemObject item, DisassemblySetList setList)
        {
            Player.SendPacket(new SP_DisassemblySetList(item, setList));
        }
        public void OnSelectedDisassemblyItem(ItemObject item, byte index)
        {
            Player.SendPacket(new SP_AddDisassemblyItem(item, index));
        }
        public void OnUpdateBoard(int droppedNumber = 0)
        {
            Player.SendPacket(new SP_Board(droppedNumber));
        }
        #endregion
        #region Actions
        public void MoveItem(uint itemObjectId, StorageType source, StorageType destination, short slot = -1)
        {
            var sourceStorage = Player.GetStorage(source);
            var destinationStorage = Player.GetStorage(destination);

            if (!sourceStorage.Contains(itemObjectId)) return;

            var item = sourceStorage[itemObjectId];

            if (source == destination && item.Slot != slot)
            {
                item.Slot = slot;
                return;
            }

            if (source != destination && !destinationStorage.IsFull)
            {
                if (destination == StorageType.Warehouse && !item.Template.CanDepositToCharacterWarehouse)
                {
                    DisplaySystemMessage(SP_SystemMessage.STR_WAREHOUSE_CANT_DEPOSIT_ITEM);
                    return;
                }
                if (destination == StorageType.AccountWarehouse && !item.Template.CanDepositToAccountWarehouse)
                {
                    DisplaySystemMessage(SP_SystemMessage.STR_MSG_WAREHOUSE_CANT_ACCOUNT_DEPOSIT);
                    return;
                }
                if (destination == StorageType.GuildWarehouse && !item.Template.CanDepositToCharacterWarehouse)
                {
                    DisplaySystemMessage(SP_SystemMessage.STR_MSG_WAREHOUSE_CANT_LEGION_DEPOSIT);
                    return;
                }

                item.Slot = slot != -1 ? slot : item.Template.ExtraInventory == 2 ? destinationStorage.LookupExtraFreeSlot : destinationStorage.LookupFreeSlot;

                if (destination == StorageType.AccountWarehouse) item.AccountId = Player.AccountId;
                else item.AccountId = 0;

                destinationStorage.Add(item, NewItemType.AllSlot);
                OnUpdateStorage(destinationStorage);

                sourceStorage.Remove(itemObjectId, ItemRemoveType.Move);
                OnUpdateStorage(sourceStorage);
            }
        }
        public void DisplaySystemMessage(SP_SystemMessage systemMessage, int delaySec = 0)
        {
            Player.SendPacket(systemMessage, false, delaySec);
        }
        public void DisplayFriendSystemMessage(string name, FriendSystemMessage message)
        {
            Player.SendPacket(new SP_FriendSystemMessage(name, message));
        }
        public override void SayAll(string message, ChatType chatType = ChatType.Normal, short range = 50)
        {
            base.SayAll(message, chatType, range);
            Player.SendPacket(new SP_Message(Player, chatType, message));
        }
        public void PlayCutscene(short cutsceneId)
        {
            Player.SendPacket(new SP_Cutscene(cutsceneId));
        }
        public override void CancelCast()
        {
            if (Player.IsCasting)
            {
                DisplaySystemMessage(SP_SystemMessage.STR_SKILL_CANCELED);
            }
            base.CancelCast();
        }
        public void ShowNpcOnMap(int npcId)
        {
            var npc = SpawnService.Instance.GetObject(npcId);
            if (npc != null)
                Player.SendPacket(new SP_ShowNpcOnMap(npc));
        }
        public void UpdatePlayer()
        {
            Player.PlayerStats.UpdatePlayerStatsTemplate();

            SkillService.AddNewSkills(Player);

            UpdatePassiveStats();
            UpdateWorldQuests();
            QuestEngine.Instance.OnLevelUp(Player);

            Player.PlayerStats.SynchronizeLifeWithMaxStats();
            Player.PlayerStats.UpdateLifeStats();

            OnUpdateStat();

            OnUpdatePlayerLevel(Player.Level >= 66 ? PlayerLevelChangeType.HighDaeva : PlayerLevelChangeType.Starter);
        }

        public void UpdateWorldQuests()
        {
            var worldQuests = m_owner.WorldPosition.LevelInstance?.WorldMapParent.WorldQuests ?? null;
            if (worldQuests != null)
            {
                List<int> quests = new List<int>();
                foreach (var quest in worldQuests)
                {
                    if (QuestService.CheckStartConditions(Player, quest.Id))
                        quests.Add(quest.Id);
                }
                Player.SendPacket(new SP_WorldQuests(quests));
            }
        }
        public void UpdatePassiveStats()
        {
            foreach (var playerSkill in Player.SkillList.PassiveSkills)
            {
                SkillService.GetSkill(Player, playerSkill.Id, Player.ObjectId, playerSkill.Level).UseSkill();
            }
        }
        public void UseItem(uint itemObjectId, uint targetItemObjectId = 0)
        {
            var item = Player.Inventory.GetItem(itemObjectId);
            if (item == null) return;
            var target = Player.Inventory.GetItem(targetItemObjectId);
            new ItemUseEnv(Player, item, item.Template.ItemAction, target).UseItem();
        }
        public void UseDyeItem(uint itemObjectId, uint targetItemObjectId, ColorRGB color)
        {
            var item = Player.Inventory.GetItem(itemObjectId);
            if (item == null) return;
            var target = Player.Inventory.GetItem(targetItemObjectId);

            new ItemUseEnv(Player, item, new DyeingAction(color, 0), target).UseItem();
        }
        public void UseEnchantmentItem(uint itemObjectId, uint targetItemObjectId, int materialItemId = 0)
        {
            var item = Player.Inventory.GetItem(itemObjectId);
            if (item == null) return;
            var target = Player.Inventory.GetItem(targetItemObjectId);

            if (item.Template.PolishSetName != null)
                new ItemUseEnv(Player, item, item.Template.ItemAction, target).UseItem();
            else
                new ItemUseEnv(Player, item, new ItemEnchantmentAction(materialItemId), target).UseItem();
        }
        public void UseManastoneItem(uint itemObjectId, uint targetItemObjectId, bool manastoneSlot, int materialItemId = 0)
        {
            var item = Player.Inventory.GetItem(itemObjectId);
            if (item == null) return;
            var target = Player.Inventory.GetItem(targetItemObjectId);

            new ItemUseEnv(Player, item, new ManastoneAction(manastoneSlot, materialItemId), target).UseItem();
        }
        public void UseGodstoneItem(uint itemObjectId, uint targetItemObjectId)
        {
            var item = Player.Inventory.GetItem(itemObjectId);
            if (item == null) return;
            var target = Player.Inventory.GetItem(targetItemObjectId);

            new ItemUseEnv(Player, item, new GodstoneAction(), target).UseItem();
        }
        public void UseSoulBindItem(Items.ItemObject item, EquipmentSlot slot)
        {
            new ItemUseEnv(Player, item, new SoulBindAction(slot)).UseItem();
        }
        public void UseFamiliarScroll(uint itemObjectId)
        {
            var item = Player.Inventory.GetItem(itemObjectId);
            if (item == null) return;

            new ItemUseEnv(Player, item, new AddFamiliarAction()).UseItem();
        }
        public void UseMultiReturnItem(uint itemObjectId, int returnId)
        {
            var item = Player.Inventory.GetItem(itemObjectId);
            if (item == null) return;

            new ItemUseEnv(Player, item, new AddFamiliarAction()).UseItem();
        }
        public void RideRobot()
        {
            var weapon = Player.Equipment.MainHandWeapon;
            if (weapon != null && weapon.ModelTemplate.RobotTemplate != null)
            {
                m_robotTemplate = weapon.ModelTemplate.RobotTemplate;
                OnRideRobot();
            }
        }
        public void LeaveRideRobot()
        {
            m_robotTemplate = null;
            OnRideRobot();
        }
        public void Ride(RideTemplate template)
        {
            if (template == null) return;

            m_rideTemplate = template;

            Player.UnSetState(CreatureState.Active);
            Player.SetState(CreatureState.Resting);

            m_owner.ObserverController.AddObserver(m_rideAbnormalObserver);
            m_owner.ObserverController.AddObserver(m_rideAttackObserver);

            OnRideMount();
        }
        public void StartSprint()
        {
            if (!OnRide || !m_rideTemplate.CanSprint || Player.PlayerStats.FlyPoint < m_rideTemplate.StartFp || Player.IsFlying) return;
            m_sprinting = true;
            Player.PlayerStats.TriggerFlyPointReduce(m_rideTemplate.CostFp);
        }

        public void EndSprint()
        {
            if (!OnRide || !m_rideTemplate.CanSprint) return;
            m_sprinting = false;
            Player.PlayerStats.TriggerFlyPointRestore();
        }
        public void LeaveRide()
        {
            Player.UnSetState(CreatureState.Resting);
            Player.UnSetState(CreatureState.FloatingCorpse);
            Player.SetState(CreatureState.Active);

            m_rideTemplate = null;

            m_owner.ObserverController.RemoveObserver(m_rideAbnormalObserver);
            m_owner.ObserverController.RemoveObserver(m_rideAttackObserver);

            if (m_sprinting)
            {
                Player.PlayerStats.TriggerFlyPointRestore();
                m_sprinting = false;
            }

            OnLeaveRideMount();
        }

        public void UpdateReviveState()
        {
            if (Player.IsFlying) m_reviveState |= ReviveState.Flying;
            else m_reviveState &= ~ReviveState.Flying;
            //TODO pvp, prison
        }
        public void Revive(ReviveType type)
        {
            switch (type)
            {
                case ReviveType.Bind:
                case ReviveType.Obelisk:
                    ReviveService.BindRevice(Player);
                    break;
                case ReviveType.Rebirth:
                    ReviveService.RebirthRevice(Player);
                    break;
                case ReviveType.ItemSelf:
                    break;
                case ReviveType.Skill:
                    break;
                case ReviveType.Kisk:
                    break;
                case ReviveType.Instance:
                    break;
                case ReviveType.InCurrentWorld:
                    break;
                default:
                    break;
            }
        }
        public bool Request(int messageId, ARequestResponseHandler handler, int range = 0, params object[] @params)
        {
            return Request(messageId, handler, range, null, @params);
        }
        public bool Request(int messageId, ARequestResponseHandler handler, int range = 0, Func<bool> validator = null, params object[] @params)
        {
            if (!m_requests.ContainsKey(messageId) && (validator?.Invoke() ?? true))
            {
                m_requests.TryAdd(messageId, handler);
                OnRequest(messageId, handler, range, @params);
                return true;
            }
            return false;
        }

        public void Respond(int messageId, bool response)
        {
            ARequestResponseHandler handler;
            if (m_requests.TryRemove(messageId, out handler))
                handler.Handle(Player, response);
        }
        public void ChangeNameTitle(short nameId)
        {
            if (Player.Titles.ChangeNameTitle(nameId))
            {
                Player.PlayerTemplate.NameTitle = nameId;
                OnChangeNameTitle();
            }
        }
        public void ChangeBonusTitle(short bonusId)
        {
            PlayerTitle bonusTitle;
            if (Player.Titles.ChangeBonusTitle(bonusId, out bonusTitle))
            {
                Player.PlayerTemplate.BonusTitle = bonusId;
                bonusTitle?.UnapplyBonus(Player);
                Player.Titles.ActiveBonusTitle?.ApplyBonus(Player);
                OnChangeBonusTitle();
            }
        }

        public void UpdateCostumSettings(short display, DeniedStatus deny)
        {
            Player.ClientSetting.Display = display;
            Player.ClientSetting.Deny = deny;
            OnUpdateCostumSettings();
        }

        public void ShowRequstedBrokerItems(BrokerPlayer items)
        {
            OnShowRequstedBrokerItems(items);
        }
        public void ShowAddItemDialog(uint itemObjId, long avgPrice, long minPrice, long maxPrice)
        {
            OnShowAddItemDialog(itemObjId, avgPrice, minPrice, maxPrice);
        }
        public void ShowRegistedItems(IEnumerable<BrokerItem> items)
        {
            OnShowRegistedItems(items);
        }
        public void ShowSelledItems(IEnumerable<BrokerItem> items, long selledKinah)
        {
            OnShowSelledItems(items, selledKinah);
        }
        public void UnshowSelledIcon()
        {
            OnUnshowSelledIcon();
        }
        public void DisplayBrokerMessage(BrokerMessage message)
        {
            OnDisplayBrokerMessage(message);
        }
        public void UpdateCpPoint()
        {
            m_cPPoint = DataManager.Instance.PlayerExperienceSet.GetCpPoint(Player.Experience, Player.Race);
            OnUpdateCpPoint();
        }

        public void ChangeBindPosition(WorldPosition worldPosition)
        {
            Player.BindPosition.WorldId = worldPosition.WorldId;
            Player.BindPosition.Position = worldPosition.Position;
            Player.BindPosition.Heading = worldPosition.Heading;

            OnChangeBindPosition();
        }
        public void DisplayMailSystemMessage(MailSystemMessage message)
        {
            Player.SendPacket(SP_PlayerMails.CreateMailSystemMessage(message));
        }
        public void OpenExpressMailDialog()
        {
            if (m_postman != null)
                DisplaySystemMessage(SP_SystemMessage.STR_POSTMAN_ALREADY_SUMMONED);
            else if (Player.IsFlying)
                DisplaySystemMessage(SP_SystemMessage.STR_POSTMAN_UNABLE_IN_FLIGHT);
            else if (HasTask(TaskId.Postman))
                DisplaySystemMessage(SP_SystemMessage.STR_POSTMAN_UNABLE_IN_COOLTIME);
            else
            {
                m_postman = SpawnService.SpawnPostman(Player);
            }
        }

        public void CloseExpressMailDialog()
        {
            m_postman?.Controller.Delete();
            m_postman = null;
        }
        #endregion
    }
}
