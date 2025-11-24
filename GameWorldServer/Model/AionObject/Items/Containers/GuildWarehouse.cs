using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Guilds;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Items.Containers
{
    public class GuildWarehouse : PlayerStorage
    {
        #region Variables
        protected Guild m_legion;
        #endregion
        public GuildWarehouse(Guild legion, IEnumerable<ItemObject> items, byte cubeLevel) : base(null, items, StorageType.GuildWarehouse, cubeLevel)
        {
            m_legion = legion;
        }
    }
}
