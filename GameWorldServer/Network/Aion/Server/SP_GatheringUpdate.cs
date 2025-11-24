using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GatheringUpdate : ServerPacket
    {
        #region Variables
        protected GatheringTask m_gatheringTask;
        protected int m_messageId;
        #endregion
        public SP_GatheringUpdate(GatheringTask gatheringTask, int messageId)
        {
            m_gatheringTask = gatheringTask;
            m_messageId = messageId;
        }
        public override void WritePacket()
        {
            WriteUShort(m_gatheringTask.SkillId);
            WriteByte((byte)m_gatheringTask.Status);//Action
            WriteInt(m_gatheringTask.Product.Id);

            WriteLong(m_gatheringTask.ProductCount);
            switch (m_gatheringTask.Status)
            {
                case GatheringStatus.Initialize:
                    WriteInt(m_gatheringTask.Template.SuccessAdj);
                    WriteInt(m_gatheringTask.Template.FailureAdj);
                    WriteInt(0);//Timer delay
                    break;
                case GatheringStatus.UpdateProc:
                case GatheringStatus.BlueCritical:
                case GatheringStatus.PurpleCritical:
                case GatheringStatus.Canceled://Set 0 currents
                case GatheringStatus.Success:
                    WriteInt(m_gatheringTask.CurrentSuccess);
                    WriteInt(m_gatheringTask.CurrentFailure);
                    WriteInt(700);//Timer delay
                    break;
                case GatheringStatus.Failed:
                    WriteInt(m_gatheringTask.CurrentSuccess);
                    WriteInt(m_gatheringTask.CurrentFailure);
                    WriteInt(0);//Timer delay
                    break;
            }

            WriteInt(1200);//Timer period

            WriteInt(m_messageId);//MessageId

            if (m_messageId == 0) WriteShort(0);
            else WriteAionDescription(m_gatheringTask.Product.Description.AionId);
        }
    }
}
