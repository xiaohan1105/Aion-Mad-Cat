using GameWorldServer.Database;
using GameWorldServer.Model.Quests.Enums;
using QuestCore.Enums;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Quests.Containers
{
    public class PlayerQuestList
    {
        #region Variables
        protected uint m_playerId;
        protected Dictionary<int, PlayerQuest> m_quests;
        #endregion
        #region Properties
        public IEnumerable<PlayerQuest> CompletedQuest => m_quests.Values.Where(q => q.State == QuestState.Succeed);
        public IEnumerable<PlayerQuest> UncompletedQuest => m_quests.Values.Where(q => q.State != QuestState.Succeed && q.State != QuestState.None);
        public IEnumerable<PlayerQuest> Quests => m_quests.Values;
        #endregion
        public PlayerQuestList(uint playerId)
        {
            m_playerId = playerId;
            m_quests = new Dictionary<int, PlayerQuest>();
        }

        public PlayerQuestList(uint playerId, IEnumerable<PlayerQuest> quests) : this(playerId)
        {
            foreach (var quest in quests)
            {
                m_quests.Add(quest.Id, quest);
            }
        }
        public PlayerQuest this[int questId] => m_quests[questId];
        public bool Contains(int questId) => m_quests.ContainsKey(questId);
        public bool IsCompleted(ushort questId)
        {
            if (Contains(questId))
            {
                var quest = this[questId];
                return quest.State == QuestState.Succeed || quest.State == QuestState.Reward;
            }
            return false;
        }
        public bool Add(PlayerQuest newPlayerQuest)
        {
            return m_quests.TryAdd(newPlayerQuest.Id, newPlayerQuest);
        }
        public bool AddRange(IEnumerable<PlayerQuest> newPlayerQuests)
        {
            bool result = true;
            foreach (var newQuest in newPlayerQuests)
            {
                if (newQuest.PlayerId != m_playerId) newQuest.PlayerId = m_playerId;
                if (!m_quests.TryAdd(newQuest.Id, newQuest)) result = false;
            }
            return result;
        }
        public bool Remove(int questId)
        {
            return Remove(questId, out _);
        }
        public bool Remove(int questId, out PlayerQuest removedQuest)
        {
            if (m_quests.Remove(questId, out removedQuest))
            {
                GameDbCollection.Instance.Quests.RemoveObject(removedQuest.DBPlayerQuest);
                return true;
            }
            return false;
        }
        public bool RemoveRange(IEnumerable<int> questIds)
        {
            bool result = true;
            List<PlayerQuest> removedQuests = new List<PlayerQuest>();
            PlayerQuest removedQuest;
            foreach (var questId in questIds)
            {
                if (!m_quests.Remove(questId, out removedQuest)) 
                { 
                    result = false; 
                }
                else
                {
                    removedQuests.Add(removedQuest);
                }
            }
            GameDbCollection.Instance.Quests.RemoveObjects(removedQuests.Select(q => q.DBPlayerQuest));
            return result;
        }
    }
}
