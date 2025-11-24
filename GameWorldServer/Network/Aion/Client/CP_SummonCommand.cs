using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SummonCommand : ClientPacket
    {
        #region Variables
        protected SummonMode m_mode;
        protected uint m_summonObjectId;
        protected uint m_targetObjectId;
        #endregion
        public override void ReadProcessPacket()
        {
            m_mode = (SummonMode)ReadByte();
            m_summonObjectId = ReadUInt();
            m_summonObjectId = (uint)ReadInt();
            m_targetObjectId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;

            if (player.PlayerController.Summon == null)
            {
                Log.Warn($"Summon command without active summon on {player.Name}");
                return;
            }
            var summon = player.PlayerController.Summon;
            SummonService.DoMode(m_mode, summon, m_targetObjectId, UnsummonType.Command);
        }
    }
}
