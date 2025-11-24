using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Teams.Alliance.Services;
using GameWorldServer.Model.AionObject.Teams.Party.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_InviteToTeam : ClientPacket
    {
        #region Variables
        InviteType m_type;
        string m_name;

        public override void ReadProcessPacket()
        {
            m_type = (InviteType)ReadByte();
            m_name = ReadString();
        }

        public override void RunProcessPacket()
        {
            var inviter = ((AionClientConnection)Connection).Player;
            var invited = WorldService.Instance.GetPlayer(m_name);
            if (invited != default)
            {
                if (invited.ClientSetting.Deny.HasFlag(DeniedStatus.InviteTeam))
                {
                    inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_REJECTED_INVITE_PARTY(m_name));
                    return;
                }
                switch (m_type)
                {
                    case InviteType.Party:
                        PlayerPartyService.InviteToParty(inviter, invited);
                        break;
                    case InviteType.Alliance:
                        PlayerAllianceService.InviteToAllince(inviter, invited);
                        break;
                    case InviteType.League:
                        break;
                    default:
                        break;
                }
            }
            else
            {
                inviter.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_NO_SUCH_USER(m_name));
            }
        }
        #endregion

    }
    enum InviteType
    {
        Party = 0,
        Alliance = 12,
        League = 28
    }
}
