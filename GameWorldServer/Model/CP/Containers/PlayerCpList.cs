using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.CP.Containers
{
    public class PlayerCpList
    {
        #region Variables
        protected uint m_playerId;
        protected ConcurrentDictionary<int, PlayerCP> m_playerCps;
        protected ConcurrentDictionary<int, PlayerCP> m_removePlayerCps;
        #endregion
        #region Properties
        public IEnumerable<PlayerCP> PlayerCPs => m_playerCps.Values;
        public ConcurrentDictionary<int, PlayerCP> RemovePlayerCps => m_removePlayerCps;
        #endregion
        public PlayerCpList(uint playerId, IEnumerable<PlayerCP> playerCPs = null)
        {
            m_playerId = playerId;
            if (playerCPs != null)
                m_playerCps = new ConcurrentDictionary<int, PlayerCP>(playerCPs.ToDictionary(c => c.Template.Id));
            else
                m_playerCps = new ConcurrentDictionary<int, PlayerCP>();
            m_removePlayerCps = new ConcurrentDictionary<int, PlayerCP>();
        }
        public void AddPoints(params UseCp[] useCps)
        {
            foreach (var ucp in useCps)
            {
                if (ucp.Point > 0)
                    AddPoint(ucp.Template.Id, ucp.Point);
                else
                    RemoveCp(ucp.Template.Id);
            }
        }
        public void AddPoint(int id, short point)
        {
            if (!m_playerCps.ContainsKey(id))
            {
                m_playerCps.TryAdd(id, new PlayerCP(m_playerId, id));
            }
            m_playerCps[id].AddPoint(point);

            if (m_removePlayerCps.ContainsKey(id))
                m_removePlayerCps.TryRemove(id, out _);
        }
        public void RemoveCp(int id)
        {
            PlayerCP removed;
            if (m_playerCps.TryRemove(id, out removed))
                m_removePlayerCps.TryAdd(id, removed);
        }
    }
}
