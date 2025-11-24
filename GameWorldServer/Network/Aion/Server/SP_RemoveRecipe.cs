using Common.Network.Packets.Aion;
using GameWorldServer.Model.Recipes;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_RemoveRecipe : ServerPacket
    {
        #region Variables
        PlayerRecipe m_recipe;
        #endregion
        public SP_RemoveRecipe(PlayerRecipe recipe)
        {
            m_recipe = recipe;
        }
        public override void WritePacket()
        {
            WriteInt(m_recipe.Id);
        }
    }
}
