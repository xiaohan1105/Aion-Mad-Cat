using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.Recipes.Templates;

namespace GameWorldServer.Model.Recipes
{
    public class PlayerRecipe
    {
        #region Variables
        protected DBPlayerRecipe m_dBPlayerRecipe;
        protected CombineRecipeTemplate m_template;
        #endregion
        #region Properties
        public DBPlayerRecipe DBPlayerRecipe => m_dBPlayerRecipe;
        public uint PlayerId => m_dBPlayerRecipe.PlayerId;
        public int Id => m_dBPlayerRecipe.Id;
        public ushort UsedCount { get => m_dBPlayerRecipe.UsedCount; set => m_dBPlayerRecipe.UsedCount = value; }
        public long Cooltime { get => m_dBPlayerRecipe.Cooltime; set => m_dBPlayerRecipe.Cooltime = value; }
        public CombineRecipeTemplate Template => m_template;
        public int NameId => m_template?.Description.AionId ?? 0;
        #endregion
        public PlayerRecipe(DBPlayerRecipe dBPlayerRecipe)
        {
            m_dBPlayerRecipe = dBPlayerRecipe;
            m_template = DataManager.Instance.CombineRecipes[m_dBPlayerRecipe.Id];
        }
        public PlayerRecipe(uint playerId, int id) : this(new DBPlayerRecipe(playerId, id))
        {

        }
        internal void SetPlayerId(uint playerId)
        {
            m_dBPlayerRecipe.PlayerId = playerId;
        }
    }
}
