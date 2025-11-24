using GameWorldServer.Model.Abyss.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.Guilds;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Abyss
{
    public class AbyssInfo
    {
        #region Variables
        protected AbyssTemplate m_template;
        protected Race m_race;
        protected byte m_grade;
        protected bool m_shield;
        protected Dictionary<string, List<AbyssNpcObject>> m_abyssNpcs;
        protected Guild m_guild;//TODO
        #endregion
        #region Properties
        public int AbyssId => m_template.Id;
        public AbyssTemplate Template => m_template;
        public Race Race => m_race;
        public byte Grade => m_grade;
        public bool Shield => m_shield;
        public IEnumerable<AbyssNpcObject> NpcObjects => m_abyssNpcs.SelectMany(d => d.Value);
        public Guild Guild => m_guild;
        #endregion
        public AbyssInfo(AbyssTemplate template, Race race = Race.Dragon)
        {
            m_template = template;
            m_race = race;
            m_grade = 1;
            m_shield = false;
            m_abyssNpcs = new Dictionary<string, List<AbyssNpcObject>>();
            m_guild = null;//TODO
        }
        public bool ContainsTerritory(string territoryName) => m_abyssNpcs.ContainsKey(territoryName);
        public void AddNpc(AbyssNpcObject npc, string territoryName)
        {
            if(!m_abyssNpcs.ContainsKey(territoryName))
                m_abyssNpcs.Add(territoryName, new List<AbyssNpcObject>());

            m_abyssNpcs[territoryName].Add(npc);
        }
        public IEnumerable<AbyssNpcObject> RemoveNpcs(string territoryName)
        {
            List<AbyssNpcObject> removedNpcs;
            m_abyssNpcs.Remove(territoryName, out removedNpcs);
            return removedNpcs;
        }
        public bool ChangeShield(bool shield)
        {
            if (m_shield == shield)
                return false;

            m_shield = shield;
            return true;
        }
    }
}
