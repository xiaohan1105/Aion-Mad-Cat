using AiCore.Enums;
using AiCore.Templates.Enums;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Effects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Transform;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.Dialogs.Services;
using GameWorldServer.Model.Quests.Engines;
using GameWorldServer.Model.World.Templates.Spawns;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers
{
    public class NpcController : ACreatureController
    {
        readonly object m_lootlock = new object();
        #region Variables
        #region Drops
        protected bool m_freeDrop;
        protected PlayerObject m_looter;
        #endregion
        protected bool m_disabledDefaultDialog;
        #endregion
        #region Properties
        public NpcObject NpcOwner => (NpcObject)m_owner;
        public NpcNearbyList NpcNearbyList => (NpcNearbyList)m_nearbylist;
        public NpcMoveController NpcMoveController => (NpcMoveController)m_moveController;
        public NpcAttackController NpcAttackController => (NpcAttackController)m_attackController;
        public ANpcAi NpcAi => (ANpcAi)m_creatureAi;
        public bool DisabledDefaultDialog { get => m_disabledDefaultDialog; set => m_disabledDefaultDialog = value; }
        #endregion
        public NpcController(ANpcAi npcAi) : base(new NpcNearbyList(), new NpcMoveController(), new CreatureEffectController(), new NpcAttackController(), new CreatureTransformController(), npcAi)
        {
            
        }
        #region Events
        public override void OnSeeObject(VisibleObject seeingObject)
        {

        }
        public override void OnLostSeeObject(VisibleObject lostedSeeingObject)
        {
            base.OnLostSeeObject(lostedSeeingObject);
            if (lostedSeeingObject is ACreatureObject)
            {
                m_attackController.RemoveAggro(lostedSeeingObject as ACreatureObject);
            }
        }
        public override void OnChangeTarget()
        {
            if (!NpcOwner.CreatureStats.AlreadyDespawn)
            {
                m_owner.SendPacketNearbyObjects(new SP_LookAtObject(m_owner));
            }
        }
        public void OnChangeDir()
        {
            if (!NpcOwner.CreatureStats.AlreadyDespawn)
            {
                m_owner.SendPacketNearbyObjects(new SP_LookAtObject(m_owner));
            }
        }
        #region Spawns
        public override void OnBeforeSpawn()
        {
            base.OnBeforeSpawn();

            if (NpcOwner.NpcTemplate.InitState != 0)
                NpcOwner.SetState(NpcOwner.NpcTemplate.InitState);
            else
                NpcOwner.SetState(CreatureState.NpcIdle);

            AiTaskManager.Instance.Add(NpcAi);
        }
        public override void OnAfterSpawn()
        {
            if (NpcOwner.SpawnLocation is SpawnLocation location)
            {
                int initTime = location.InitialSpawnTime;
                if (initTime > 0)
                {
                    ThreadPoolManager.Schedule($"{m_owner.ObjectId}_spawn_init", () => OnNpcAfterSpawn(), initTime);
                }
                else OnNpcAfterSpawn();
            }

        }
        protected void OnNpcAfterSpawn()
        {
            base.OnAfterSpawn();
            if (m_owner.WorldPosition.LevelRegion.IsActive)
            {
                if (NpcAi.AttackTargetAfterSpawn)
                {
                    m_creatureAi.AttackMostHating();
                }
            }
        }
        public override void OnDespawn()
        {
            base.OnDespawn();
            m_despawnType = DespawnType.DieRed;
        }
        public override void OnRespawn()
        {

        }
        #endregion
        #region Dialogs
        public void OnDropRequest(PlayerObject player)
        {
            if (m_looter != null)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_LOOT_FAIL_ONLOOTING);
                return;
            }
            player.SendPacket(new SP_DropItems(NpcOwner));
            player.SendPacket(new SP_DropStatus(m_owner.ObjectId, DropStatus.Busy));
            player.UnSetState(CreatureState.Active);
            player.SetState(CreatureState.Looting);
            player.SendPacketNearbyObjects(new SP_Emotion(player, Array.Exists(NpcOwner.RegistedDropItems, d => d != null && d.QuestItem) ? EmotionType.QuestLoot_Start : EmotionType.Loot_Start, 0, m_owner.ObjectId), true);
        }
        public void OnLootPlayer(PlayerObject player, byte dropIndex)
        {
            DropItem requestedItem = null;
            lock (m_lootlock)
            {
                requestedItem = NpcOwner.RegistedDropItems[dropIndex];
            }
            if (!requestedItem?.ContainsPlayer(player.ObjectId) ?? true)
                return;

            if (requestedItem.ItemId == Storage.KinahId)
            {
                //TODO distribute Kinah in Group same amount for all party members
                ItemService.AddKinah(player, requestedItem.Count);
            }
            else
                ItemService.AddNewItem(player, requestedItem.ItemId, requestedItem.Count, null, 0, requestedItem.QuestItem ? NewItemType.QuestWorkItem : NewItemType.Collect);

            lock (m_lootlock)
            {
                NpcOwner.RegistedDropItems[dropIndex] = null;
            }

            if (!Array.TrueForAll(NpcOwner.RegistedDropItems, d => d == null))
            {
                player.SendPacket(new SP_DropItems(NpcOwner));
            }
            else
            {
                player.SendPacket(new SP_DropStatus(m_owner.ObjectId, DropStatus.Empty));
                player.UnSetState(CreatureState.Looting);
                player.SetState(CreatureState.Active);
                player.SendPacketNearbyObjects(new SP_Emotion(player, Array.Exists(NpcOwner.RegistedDropItems, d => d != null && d.QuestItem) ? EmotionType.QuestLoot_End : EmotionType.Loot_End, 0, m_owner.ObjectId), true);
                Delete();
            }
        }
        public void OnDropClose(PlayerObject player)
        {
            player.UnSetState(CreatureState.Looting);
            player.SetState(CreatureState.Active);
            player.SendPacketNearbyObjects(new SP_Emotion(player, Array.Exists(NpcOwner.RegistedDropItems, d => d != null && d.QuestItem) ? EmotionType.QuestLoot_End : EmotionType.Loot_End, 0, m_owner.ObjectId), true);
            
            //TODO Party

            m_owner.SendPacketNearbyObjects(new SP_DropStatus(m_owner.ObjectId, DropStatus.Free));
            m_looter = null;
        }
        public override void OnDialogRequest(PlayerObject player)
        {
            base.OnDialogRequest(player);
            if (!m_disabledDefaultDialog)
                player.ShowHtmlPage(10); ;//select_quest
            m_disabledDefaultDialog = false;
        }
        public override void OnHyperlinkClick(PlayerObject player, short hyperLinkId, int questId)
        {
            if (!DataManager.Instance.HyperLinks.Contains(hyperLinkId)) return;

            var link = DataManager.Instance.HyperLinks[hyperLinkId];

            m_creatureAi.OnUserEvent(CreatureAiUserEvent.HyperlinkClicked, AiEnv.OnHyperlinkClickedEvent(NpcOwner, player, link));

            if (!QuestEngine.Instance.OnHyperlinkClicked(player, link, questId))
            {
                DialogService.TalkToUser(CreatureOwner, player, link, questId);
            }
        }
        #endregion
        public override void OnDie(ACreatureObject killer)
        {
            m_owner.SendPacketNearbyObjects(new SP_Emotion(CreatureOwner, EmotionType.Death, 0, m_owner != killer ? killer.ObjectId : 0));
            if (killer is PlayerObject player)
            {
                QuestEngine.Instance.OnKilledNpc(player, NpcOwner);
                PlayerService.PlayerAddExp(player, (long)Math.Round(NpcOwner.NpcTemplate.Exp), Model.Enums.RewardType.HuntingExp);
                AbyssPlayerService.AddAbyssPoint(player, NpcOwner.NpcTemplate.AbyssPoint, true);
                AbyssPlayerService.AddGloryPoint(player, NpcOwner.NpcTemplate.GloryPoint);
                player.PlayerStats.IncreaseDamagePoint(NpcOwner.NpcTemplate.DamagePoint);
            }
            DropService.RegisterDrop(NpcOwner);
            int respawnTime = 0;
            if (NpcOwner.SpawnLocation is SpawnLocation)
            {
                respawnTime = ((SpawnLocation)NpcOwner.SpawnLocation).SpawnTime;
            }
            if (NpcOwner.SpawnLocation is PartyMemberLocation paryMember)
            {
                respawnTime = paryMember.Filltime;
                if (respawnTime == 0)
                {
                    respawnTime = paryMember.PartyNpcSpawn.SpawnTime;
                }
            }
            if (respawnTime > 0 && NpcOwner.SpawnLocation is SpawnLocation location && !location.Territory.NoRespawn)
            {
                NpcOwner.RespawnDate = DateTime.Now.AddSeconds(respawnTime);
                RespawnTaskManager.Instance.Add(NpcOwner);
            }
            base.OnDie(killer);
            if ((NpcOwner.RegistedDropItems?.Length ?? 0) == 0)
            {
                Delete();
            }
        }
        #endregion
        #region Actions
        public override void Delete()
        {
            base.Delete();
            AiTaskManager.Instance.Remove(NpcAi);//TODO
        }
        public void Say(string clientStringName, PlayerObject target, ChatType chatType = ChatType.Normal)
        {
            var stringName = Utility.Normalize(clientStringName);
            if (DataManager.Instance.Strings.Contains(stringName))
            {
                Say(DataManager.Instance.Strings[stringName], target, chatType);
            }
        }
        public void Say(ClientStringTemplate clientString, PlayerObject target, ChatType chatType = ChatType.Normal)
        {
            target.PlayerController.OnMessage(new CreatureMessage(CreatureOwner, clientString, chatType));
        }
        public void SayToAllStr(string clientStringName, ChatType chatType = ChatType.Normal, short range = 50, params object[] stringParams)
        {
            var stringName = Utility.Normalize(clientStringName);
            if (DataManager.Instance.Strings.Contains(stringName))
            {
                SayToAllStr(DataManager.Instance.Strings[stringName], chatType, range, stringParams);
            }
            else
            {
                SayAll(clientStringName, chatType, range);
            }
        }
        public void SayToAllStr(ClientStringTemplate clientString, ChatType chatType = ChatType.Normal, short range = 50, params object[] stringParams)
        {
            m_owner.NearbyList.DoOnAllPlayers(p => { if (GameMathHelper.IsInRange(m_owner, p, range)) p.PlayerController.OnMessage(new CreatureMessage(CreatureOwner, clientString, chatType, stringParams)); });
        }

        public void ChangeDir(byte direction)
        {
            m_owner.WorldPosition.Heading = direction;
            OnChangeDir();
        }
        public override void FleeFrom(ACreatureObject creature)
        {
            base.FleeFrom(creature);
            AiWalkService.GotoStoragePoint(NpcAi);
        }
        #endregion
    }
}
