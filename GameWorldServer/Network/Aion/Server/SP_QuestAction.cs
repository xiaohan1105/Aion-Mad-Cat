using Common.Network.Packets.Aion;
using GameWorldServer.Model.Quests;
using QuestCore.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_QuestAction : ServerPacket
    {
        QuestAction m_action;
        PlayerQuest m_quest;

        public SP_QuestAction(QuestAction action, PlayerQuest quest)
        {
            m_action = action;
            m_quest = quest;
        }

        public override void WritePacket()
        {
            WriteByte((byte)m_action);
            WriteInt(m_quest.Id);
            switch (m_action)
            {
                case QuestAction.Accept:
                    WriteByte((byte)m_quest.State);
                    WriteByte(0);
                    WriteInt(m_quest.Sections);
                    WriteShort(0);
                    WriteByte(0);
                    break;
                case QuestAction.Steps:
                    WriteByte((byte)m_quest.State);
                    WriteByte(0);
                    WriteInt(m_quest.Sections);
                    WriteShort(0);
                    break;
                case QuestAction.Delete:
                    WriteInt(0);
                    break;
                case QuestAction.Timer:
                    WriteInt(0);//Timer
                    WriteByte(1);
                    WriteShort(0);
                    WriteByte(1);
                    break;
                case QuestAction.Share:
                    WriteUInt(m_quest.PlayerId);
                    WriteInt(0);
                    break;
                default:
                    break;
            }
        }
    }
}
