using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_PlayerCheckName : ClientPacket
    {
        protected string m_name;

        public override void ReadProcessPacket()
        {
            m_name = ReadString();
        }

        public override void RunProcessPacket()
        {
            if(PlayerService.Instance.CheckNameExists(m_name))
            {
                Connection.SendPacket(new SP_PlayerCheckName(PlayerCreateResponse.NameAlreadyUsed));
            }
            else
            {
                Connection.SendPacket(new SP_PlayerCheckName(PlayerCreateResponse.Success));
            }
        }
    }
}
