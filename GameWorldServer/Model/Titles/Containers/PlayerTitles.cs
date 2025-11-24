using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Titles.Templates;
using GameWorldServer.Tasks.Manager;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Titles.Containers
{
    public class PlayerTitles
    {
        #region Variables
        protected uint m_playerId;
        protected Dictionary<short, PlayerTitle> m_titles;
        protected PlayerTitle m_activeNameTitle;
        protected PlayerTitle m_activeBonusTitle;
        #endregion
        #region Properties
        public uint PlayerId => m_playerId;
        public short Count => (short)m_titles.Count;
        public IEnumerable<PlayerTitle> Titles => m_titles.Values;
        public PlayerTitle ActiveNameTitle => m_activeNameTitle;
        public PlayerTitle ActiveBonusTitle => m_activeBonusTitle;
        #endregion
        public PlayerTitles(uint playerId)
        {
            m_playerId = playerId;
            m_titles = new Dictionary<short, PlayerTitle>();
        }
        public PlayerTitles(uint playerId, IEnumerable<PlayerTitle> titles)
        {
            m_playerId = playerId;
            m_titles = titles.ToDictionary(t => t.Id);
        }
        public bool Contains(short titleId) => m_titles.ContainsKey(titleId);
        public bool Contains(string titleName) => m_titles.Any(t => t.Value.Template.Name == titleName);
        public void Clear() => m_titles.Clear();
        public void InitializeExpirables(PlayerObject player)
        {
            foreach (var title in m_titles.Values)
            {
                if (title.DispearTime.HasValue && title.DispearTime.Value != DateTime.MinValue)
                    ExpirableTaskManager.Instance.Add(title, player);
            }
        }
        public void InitializeActiveTitle(short nameId, short bonusId)
        {
            if (nameId != -1)
                m_activeNameTitle = m_titles[nameId];
            if (bonusId != -1)
                m_activeBonusTitle = m_titles[bonusId];
        }
        public bool AddTitle(TitleTemplate template, int secondTime)
        {
            return AddTitle(template, secondTime, out _);
        }
        public bool AddTitle(TitleTemplate template, int secondTime, out PlayerTitle newTitle)
        {
            newTitle = null;
            if (m_titles.ContainsKey((short)template.Id)) return false;
            m_titles.Add((short)template.Id, newTitle = new PlayerTitle(m_playerId, template, secondTime == 0 ? default : DateTime.Now.AddSeconds(secondTime)));
            return true;
        }
        public bool Remove(short id)
        {
            return Remove(id, out _);
        }
        public bool Remove(short id, out PlayerTitle title)
        {
            title = null;
            if (!m_titles.ContainsKey(id)) return false;
            m_titles.Remove(id, out title);
            return true;
        }
        public bool ChangeNameTitle(short titleId)
        {
            if (m_titles.ContainsKey(titleId))
            {
                m_activeNameTitle = m_titles[titleId];
                return true;
            }
            else if (titleId == -1)
            {
                m_activeNameTitle = null;
                return true;
            }
            return false;
        }
        public bool ChangeBonusTitle(short titleId, out PlayerTitle oldTitle)
        {
            oldTitle = m_activeBonusTitle;
            if (m_titles.ContainsKey(titleId))
            {
                m_activeBonusTitle = m_titles[titleId];
                return true;
            }
            else if (titleId == -1)
            {
                m_activeBonusTitle = null;
                return true;
            }
            return false;
        }
    }
}
