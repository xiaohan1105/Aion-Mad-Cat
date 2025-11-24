using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.Dialogs.Templates;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ShowDialogWindow : ServerPacket
    {
        VisibleObject m_target;
        short m_htmlPageId;
        int m_questId;

        public SP_ShowDialogWindow(VisibleObject target, short htmlPageId, int questId = 0)
        {
            m_target = target;
            m_htmlPageId = htmlPageId;
            m_questId = questId;
        }

        public override void WritePacket()
        {
            WriteUInt(m_target?.ObjectId ?? 0);
            WriteShort(m_htmlPageId);
            WriteInt(m_questId);
            WriteShort(0);
            WriteShort(0);
        }
    }
}
