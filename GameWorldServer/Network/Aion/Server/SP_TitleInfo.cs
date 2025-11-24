using Common.Network.Packets.Aion;
using GameWorldServer.Model.Titles.Containers;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_TitleInfo : ServerPacket
    {
        byte m_action;
        PlayerTitles m_titles;

        public SP_TitleInfo(int action, PlayerTitles titles)
        {
            m_action = (byte)action;
            m_titles = titles;
        }
        public override void WritePacket()
        {
            WriteByte(m_action);
            switch (m_action)
            {
                case 0:
                    WriteByte(0);
                    WriteByte(1);
                    WriteShort(m_titles.Count);
                    foreach (var title in m_titles.Titles)
                    {
                        WriteInt(title.Id);
                        WriteInt(title.RemainingTime);
                    }
                    break;
                case 1: // self set
                    WriteShort(m_titles.ActiveNameTitle?.Id ?? -1);
                    break;
                case 2:
                    WriteInt(m_titles.ActiveBonusTitle?.Id ?? -1);
                    break;
                case 3: // broad set
                    WriteUInt(m_titles.PlayerId);
                    WriteShort(m_titles.ActiveNameTitle?.Id ?? -1);
                    break;
                case 4: // Mentor flag self
                    WriteShort(0);//TODO
                    break;
                case 5:// broad set mentor fleg
                    WriteUInt(m_titles.PlayerId);
                    WriteShort(0);//TODO
                    break;
                case 6:// Title wich will take BonusStats from
                    WriteShort(m_titles.ActiveBonusTitle?.Id ?? -1);
                    break;
                case 7:// Unk 4.7
                    WriteInt(1);
                    break;
                default:
                    break;
            }
        }
    }
}
