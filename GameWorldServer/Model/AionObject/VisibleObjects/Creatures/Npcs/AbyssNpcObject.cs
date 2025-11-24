using GameWorldServer.Model.Abyss;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs
{
    public class AbyssNpcObject : NpcObject
    {
        #region Variables
        protected AbyssInfo m_abyssInfo;
        #endregion
        #region Properties
        public AbyssInfo AbyssInfo => m_abyssInfo;
        #endregion
        public AbyssNpcObject(uint objectId, NpcTemplate template, NpcController controller, LocationTemplate spawnPoint, AbyssInfo abyssInfo, PlayerObject master) : base(objectId, template, controller, spawnPoint, master)
        {
            m_abyssInfo = abyssInfo;
        }
    }
}
