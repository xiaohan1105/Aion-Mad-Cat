using Common.Models;
using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion.Services;

namespace GameWorldServer.Network.Login.Client
{
    public class CPL_AccountAuthenticationResponse : ClientPacket
    {
        Account m_account;
        bool m_success;
        public override void ReadProcessPacket()
        {
            m_success = ReadBool();
            if(m_success)
            {
                m_account = new Account(ReadInt(), ReadString(), ReadByte(), ReadLong());
                m_account.SessionKey = new SessionKey(m_account.Id)
                {
                    KeyLogin = ReadInt(),
                    KeyWorld1 = ReadInt(),
                    KeyWorld2 = ReadInt()
                };
            }
            else
            {
                m_account = new Account(0, ReadString());
            }
        }

        public override void RunProcessPacket()
        {
            NetworkService.Instance.AuthenticationResponse(ref m_account, m_success);
        }
    }
}
