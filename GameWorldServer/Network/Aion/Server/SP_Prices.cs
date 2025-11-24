using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Prices : ServerPacket
    {
        #region Variables
        int m_buyPrice;
        int m_modifPrice;
        int m_taxPrice;
        #endregion
        public SP_Prices(int buyPrice, int modifPrice, int taxPrice)
        {
            m_buyPrice = buyPrice;
            m_modifPrice = modifPrice;
            m_taxPrice = taxPrice;
        }
        public override void WritePacket()
        {
            //WriteByte((byte)m_buyPrice);//100% => 700 101% => 707 kinah
            //WriteByte((byte)m_modifPrice);//100% => 700 101% => 707 kinah
            //WriteByte((byte)m_taxPrice);//100% => 700 101% => 707 kinah
            WriteByte(100);
            WriteByte(100);
            WriteByte(100);
        }
    }
}
