using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Config.Model;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources
{
    public class GatheringTask : ICasteable
    {
        #region Variables
        protected SimpleTask m_task;
        protected PlayerObject m_gatherer;
        protected GatherObject m_gatherObject;
        protected ItemTemplate m_productTemplate;
        protected long m_productCount;
        protected GatheringStatus m_status;
        protected int m_currentSuccessValue;
        protected int m_currentFailureValue;
        #endregion
        #region Properties
        public uint ObjectId => m_gatherer.ObjectId;
        public PlayerObject Gatherer => m_gatherer;
        public GatherSrcTemplate Template => m_gatherObject.Template as GatherSrcTemplate;
        public ItemTemplate Product => m_productTemplate;
        public long ProductCount => m_productCount;
        public GatheringStatus Status => m_status;
        public ushort SkillId => Template.HarvestSkill.GetSkillId();
        public int CurrentSuccess => m_currentSuccessValue;
        public int CurrentFailure => m_currentFailureValue;
        public DateTime EndCastTime => DateTime.Now;
        public short SkillLvlDiff => (short)MathF.Abs(m_gatherer.SkillList[Template.HarvestSkill.GetSkillId()].Level - Template.SkillLevel);
        #endregion
        public GatheringTask(PlayerObject caster, GatherObject gatherObject, bool extra = false)
        {
            m_gatherer = caster;
            m_gatherObject = gatherObject;
            m_productTemplate = extra ? DataManager.Instance.ItemTemplates[Template.ExtraMaterials.Select] : DataManager.Instance.ItemTemplates[Template.Materials.Select];
            m_productCount = 3;
            m_status = GatheringStatus.Initialize;
        }
        public void StartCast()
        {
            m_gatherer.PlayerController.CastingObject = this;
            OnStart();
            m_task = ThreadPoolManager.Schedule($"Gathering {m_gatherObject.Name} {m_gatherer.Name}", () =>
            {
                if (m_gatherer == null)
                {
                    m_task?.Deactivate();
                }
                else if (OnUpdateProc())
                {
                    EndCast();
                    m_task?.Deactivate();
                }
            }, 700, 1200);
        }
        public void CancelCast()
        {
            m_status = GatheringStatus.Canceled;
            m_gatherer.PlayerController.OnUpdateGathering(1330051);
            m_gatherer.PlayerController.OnUpdateGatherAnimation(2);
            m_gatherer.PlayerController.CastingObject = null;
            m_task?.Deactivate();
        }

        public void EndCast()
        {
            m_gatherer.PlayerController.CastingObject = null;
            m_gatherObject.GatherController.CompleteGathering();
            m_task?.Deactivate();
        }
        protected void Analyze()
        {
            int critVal = 9;//Utility.Random.Next(55000) / (SkillLvlDiff + 1);
            if (critVal < GatherConfig.Instance.PurpleChance)
            {
                m_status = GatheringStatus.PurpleCritical;
                m_currentSuccessValue = Template.SuccessAdj;
                return;
            }
            else if (critVal < GatherConfig.Instance.BlueChance)
            {
                m_status = GatheringStatus.BlueCritical;
            }
            else if (critVal < GatherConfig.Instance.InstantChance)
            {
                m_status = GatheringStatus.UpdateProc;
                m_currentSuccessValue = Template.SuccessAdj;
                return;
            }

            float mod = MathF.Sqrt((float)(SkillLvlDiff / 450f * 100f + Utility.Random.NextDouble() * 10f));
            if (mod < 0)
            {
                m_currentFailureValue = (int)(m_currentFailureValue - mod);
            }
            else
            {
                m_currentSuccessValue = (int)(m_currentSuccessValue + mod);
            }
            if (m_currentSuccessValue >= Template.SuccessAdj)
                m_currentSuccessValue = Template.SuccessAdj;
            else if (m_currentFailureValue >= Template.FailureAdj)
                m_currentFailureValue = Template.FailureAdj;
        }
        public void OnStart()
        {
            m_currentSuccessValue = 0;
            m_currentFailureValue = 0;

            m_gatherer.PlayerController.OnUpdateGathering(1330011);
            OnUpdateProc();
            m_gatherer.PlayerController.OnUpdateGatherAnimation(0);
            m_gatherer.PlayerController.OnUpdateGatherAnimation(1);
        }
        protected bool OnUpdateProc()
        {
            m_status = GatheringStatus.UpdateProc;
            if (m_currentSuccessValue == Template.SuccessAdj)
                return OnSuccessFinish();
            if (m_currentFailureValue == Template.FailureAdj)
                return OnFailureFinish();

            Analyze();

            m_gatherer.PlayerController.OnUpdateGathering();

            return false;
        }
        protected bool OnSuccessFinish()
        {
            m_status = GatheringStatus.Success;
            m_gatherer.PlayerController.OnUpdateGatherAnimation(2);
            m_gatherer.PlayerController.OnUpdateGathering();

            m_gatherer.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_EXTRACT_GATHER_SUCCESS_1_BASIC(m_productTemplate.Description.AionId));

            if (Template.EraseValue > 0 && Template.RequiredItem != null)
            {
                ItemService.DeleteItems(m_gatherer, Template.RequiredItem, Template.EraseValue, ItemRemoveType.Use);
            }
            ItemService.AddNewItem(m_gatherer, m_productTemplate.Name, m_productCount);
            //TODO Skill exp
            EndCast();
            return true;
        }
        protected bool OnFailureFinish()
        {
            m_status = GatheringStatus.Failed;
            m_gatherer.PlayerController.OnUpdateGathering();
            m_gatherer.PlayerController.OnUpdateGatherAnimation(3);
            EndCast();
            return true;
        }
    }
}
