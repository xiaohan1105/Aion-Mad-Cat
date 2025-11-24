using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "prices")]
    public sealed class PricesCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            int m_buyPrice = int.Parse(parameters[0]);
            int m_modifPrice = int.Parse(parameters[1]);//%
            int m_taxPrice = int.Parse(parameters[2]);//%
            admin.SendPacket(new SP_Prices(m_buyPrice, m_modifPrice, m_taxPrice));
        }
    }
}
