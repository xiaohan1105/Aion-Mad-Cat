using Common.Network.Packets.Aion;
using GameWorldServer.Model.Craft;
using GameWorldServer.Model.Craft.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_CraftUpdate : ServerPacket
    {
        #region Variables
        protected CraftingTask m_craftingTask;
        protected int m_messageId;
        #endregion
        public SP_CraftUpdate(CraftingTask craftingTask, int messageId)
        {
            m_craftingTask = craftingTask;
            m_messageId = messageId;
        }
        public override void WritePacket()
        {
            WriteUShort(m_craftingTask.SkillId);
            WriteByte((byte)m_craftingTask.Status);//Action
            WriteInt(m_craftingTask.Product.Id);

            switch (m_craftingTask.Status)
            {
                case CraftingStatus.Initialize:
                    WriteInt(m_craftingTask.Recipe.ProgressSuccessAdj);
                    WriteInt(m_craftingTask.Recipe.ProgressFailureAdj);
                    break;
                case CraftingStatus.UpdateProc:
                case CraftingStatus.BlueCritical:
                case CraftingStatus.PurpleCritical:
                case CraftingStatus.Canceled://Set 0 currents
                case CraftingStatus.Success:
                case CraftingStatus.Failed:
                    WriteInt(m_craftingTask.CurrentSuccess);
                    WriteInt(m_craftingTask.CurrentFailure);
                    break;
            }
            
            WriteInt(700);//Timer delay
            WriteInt(1200);//Timer period

            WriteInt(m_messageId);//MessageId

            if (m_messageId == 0) WriteShort(0);
            else WriteAionDescription(m_craftingTask.Product.Description.AionId);
        }
    }
}
