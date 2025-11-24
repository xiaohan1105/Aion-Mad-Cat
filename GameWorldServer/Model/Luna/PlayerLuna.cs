using GameWorldServer.Database.Model;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Luna
{
    public class PlayerLuna
    {
        #region Variables
        protected DBPlayerLuna m_dBPlayerLuna;
        protected Dictionary<int, PlayerLunaCost> m_costs;
        protected int[] m_wardrobes;
        #endregion
        #region Properties
        public DBPlayerLuna DBPlayerLuna => m_dBPlayerLuna;
        public int Consume => m_dBPlayerLuna.Consume;
        public int Keys => m_dBPlayerLuna.Keys;
        public byte WardrobeSlots => m_dBPlayerLuna.WardrobeSlots;
        public int[] Wardrobes => m_wardrobes;
        public IEnumerable<PlayerLunaCost> Costs => m_costs.Values;
        #endregion
        public PlayerLuna(DBPlayerLuna dBPlayerLuna)
        {
            m_dBPlayerLuna = dBPlayerLuna;
            InitWardrobes();
        }

        public PlayerLuna(uint playerId) : this(new DBPlayerLuna(playerId))
        {

        }
        internal void InitialzeCosts(IEnumerable<PlayerLunaCost> costs) => m_costs = costs.ToDictionary(c => c.CostId);
        protected void InitWardrobes()
        {
            m_wardrobes = new int[8];
            var items = m_dBPlayerLuna.Wardrobes.Split(',');
            for (int i = 0; i < items.Length; i++)
            {
                m_wardrobes[i] = int.Parse(items[i]);
            }
        }
        public void AddCosume(int point) => m_dBPlayerLuna.Consume += point;
        public void SubCosume(int point) => m_dBPlayerLuna.Consume -= point;
        public void AddKey(int key) => m_dBPlayerLuna.Keys += key;
        public void SubKey(int key) => m_dBPlayerLuna.Keys -= key;
        public void AddSlot(byte count) => m_dBPlayerLuna.WardrobeSlots += count;
        public bool ContainCost(int costId) => m_costs.ContainsKey(costId);
        public PlayerLunaCost GetCost(int costId) => m_costs.ContainsKey(costId) ? m_costs[costId] : null;
        public void AddCost(int costId) { if (!m_costs.ContainsKey(costId)) m_costs.Add(costId, new PlayerLunaCost(m_dBPlayerLuna.PlayerId, costId)); }

    }
}
