using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Controllers
{
    public class GatherController : ASourceController
    {
        #region Variables
        protected object m_stateLocker = new object();

        protected GatherState m_state;
        protected byte m_harvestCount;
        protected GatheringTask m_task;
        #endregion
        #region Properties
        public GatherObject Gather => m_owner as GatherObject;
        public PlayerObject Gatherer => m_task?.Gatherer;
        #endregion
        public GatherController(VisibleNearbyList nearbyList) : base(nearbyList)
        {
            m_harvestCount = 0;
        }
        #region Events
        public override void OnBeforeSpawn()
        {
            base.OnBeforeSpawn();
            m_state = GatherState.Idle;
            m_harvestCount = 0;
        }
        public override void OnDespawn()
        {
            m_despawnType = DespawnType.DieRed;
            base.OnDespawn();
        }
        #endregion
        #region Actions
        public void Gathering(PlayerObject player)
        {
            if (m_state == GatherState.Gathering)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GATHER_OUCCPIED_BY_OTHER);
                return;
            }
            var template = m_owner.Template as GatherSrcTemplate;
            if (template.CharLevelLimit != 0 && player.Level < template.CharLevelLimit)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_CANT_GATHERING_B_LEVEL_CHECK(template.CharLevelLimit));
                return;
            }
            if (!player.SkillList.Contains(template.HarvestSkill.GetSkillId()))
            {
                if (template.HarvestSkill == CombineSkill.Gathering_a)
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GATHER_INCORRECT_SKILL);
                    return;
                }
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GATHER_LEARN_SKILL(0));//TODO name Id
                return;
            }
            if (player.SkillList[template.HarvestSkill.GetSkillId()].Level < template.SkillLevel)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GATHER_OUT_OF_SKILL_POINT(0));//TODO name Id
                return;
            }
            bool m_extra = false;
            if (template.RequiredItem != null)
            {
                switch (template.CheckType)
                {
                    case GatherCheckType.EquipedItem:
                        if (!player.Equipment.Contains(template.RequiredItem)) return;
                        break;
                    case GatherCheckType.RequiredItem:
                        if (player.Inventory.GetCount(template.RequiredItem) < template.EraseValue)
                        {
                            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_CANT_GATHERING_B_ITEM_CHECK(0));//TODO name Id
                            return;
                        }
                        break;
                }
                m_extra = true;
            }
            lock (m_stateLocker)
            {
                if (m_state == GatherState.Gathering) return;

                m_state = GatherState.Gathering;
                player.ObserverController.AddObserver(ActionObserver.CreateMoveAction(() => FinishGathering(player)));
                m_task = new GatheringTask(player, m_owner as GatherObject, m_extra);
                m_task.StartCast();
            }
        }
        public void FinishGathering(PlayerObject player)
        {
            if (Gatherer == player)
            {
                lock (m_stateLocker)
                {
                    if (m_state == GatherState.Gathering)
                        m_task.CancelCast();
                    m_state = GatherState.Idle;
                    m_task = null;
                }
            }
        }
        public void CompleteGathering()
        {
            m_state = GatherState.Idle;
            if (++m_harvestCount >= Gather.GatherTemplate.HarvestCount)
            {
                Delete();
            }
        }
        #endregion
    }
}
