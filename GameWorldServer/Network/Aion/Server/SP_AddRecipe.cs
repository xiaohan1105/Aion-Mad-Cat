using Common.Network.Packets.Aion;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Model.Recipes;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AddRecipe : ServerPacket
    {
        #region Variables
        PlayerRecipe m_recipe;
        #endregion
        public SP_AddRecipe(PlayerRecipe recipe)
        {
            m_recipe = recipe;
        }
        public override void WritePacket()
        {
            WriteInt(m_recipe.Id);
            WriteBool(m_recipe.Template.CombineSkill == CombineSkill.Highcraft);
        }
    }
}
