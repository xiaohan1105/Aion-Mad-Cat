using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.World.Templates.Spawns;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons
{
    public class SummonedObject<T> : NpcObject where T : VisibleObject
    {
        #region Variables
        protected T m_creator;
        protected byte m_level;
        #endregion
        #region Properties
        public T Creator => m_creator;
        public override byte Level => m_level;
        public override Race Race => m_master.Race;
        public override string MasterName => m_creator.Name;
        #endregion
        public SummonedObject(uint objectId, NpcTemplate template, SummonedController<T> controller, LocationTemplate spawnPoint, T creator, byte lvl) : base(objectId, template, controller, spawnPoint, null)
        {
            m_creator = creator;
            m_level = lvl;
            if (creator is ACreatureObject)
            {
                m_tribe = ((ACreatureObject)(object)creator).Tribe;
            }
        }
    }
}
