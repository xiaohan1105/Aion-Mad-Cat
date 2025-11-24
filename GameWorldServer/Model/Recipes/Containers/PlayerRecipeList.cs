using Common.Utilities;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Recipes.Containers
{
    public class PlayerRecipeList
    {
        #region Variables
        protected uint m_playerId;
        protected ConcurrentDictionary<int, PlayerRecipe> m_recipes;
        protected ConcurrentDictionary<int, List<PlayerRecipe>> m_recipeDelays;
        #endregion
        #region Properties
        public IEnumerable<PlayerRecipe> Skills => m_recipes.Values;
        public IEnumerable<PlayerRecipe> Delaies => m_recipeDelays.SelectMany(s => s.Value);
        #endregion
        public PlayerRecipeList(uint playerId)
        {
            m_playerId = playerId;
            m_recipes = new ConcurrentDictionary<int, PlayerRecipe>();
            m_recipeDelays = new ConcurrentDictionary<int, List<PlayerRecipe>>();
        }
        public PlayerRecipeList(uint playerId, IEnumerable<PlayerRecipe> recipes) : this(playerId)
        {
            foreach (var r in recipes)
            {
                m_recipes.TryAdd(r.Id, r);
                if (r.Cooltime > 0)
                {
                    if (!m_recipeDelays.ContainsKey(r.Template.CraftDelayId.Value))
                    {
                        m_recipeDelays.TryAdd(r.Template.CraftDelayId.Value, new List<PlayerRecipe>());
                    }
                    m_recipeDelays[r.Template.CraftDelayId.Value].Add(r);
                }
            }
        }
        public PlayerRecipe this[int recipeId] => m_recipes[recipeId];
        public bool Contains(int recipeId) => m_recipes.ContainsKey(recipeId);
        public bool Add(PlayerRecipe newRecipe)
        {
            if (newRecipe.PlayerId != m_playerId) newRecipe.SetPlayerId(m_playerId);
            return m_recipes.TryAdd(newRecipe.Id, newRecipe);
        }
        public bool AddRange(IEnumerable<PlayerRecipe> newRecipes)
        {
            bool result = true;
            foreach (var newRecipe in newRecipes)
            {
                if (newRecipe.PlayerId != m_playerId) newRecipe.SetPlayerId(m_playerId);
                if (!m_recipes.TryAdd(newRecipe.Id, newRecipe)) result = false;
            }
            return result;
        }
        public bool Remove(int recipeId)
        {
            return Remove(recipeId, out _);
        }
        public bool Remove(int recipeId, out PlayerRecipe removedRecipe)
        {
            return m_recipes.Remove(recipeId, out removedRecipe);
        }
        public bool RemoveRange(IEnumerable<int> recipeIds)
        {
            bool result = true;
            foreach (var recipeId in recipeIds)
            {
                if (!m_recipes.Remove(recipeId, out _)) result = false;
            }
            return result;
        }
        public long GetDelay(int delayId) => m_recipeDelays[delayId].ElementAtOrDefault(0)?.Cooltime ?? 0;
        public void SetDelay(int delayId, long delay)
        {
            if (!m_recipeDelays.ContainsKey(delayId))
            {
                var skills = m_recipes.Where(s => s.Value.Template.CraftDelayId.HasValue && s.Value.Template.CraftDelayId == delayId).Select(k => k.Value);
                m_recipeDelays.TryAdd(delayId, new List<PlayerRecipe>(skills));
                return;
            }
            var delaies = m_recipeDelays[delayId];
            foreach (var skill in delaies)
            {
                skill.Cooltime = delay;
            }
        }
        public void SetNullDelay(int delayId)
        {
            if (m_recipeDelays.ContainsKey(delayId))
            {
                var delaies = m_recipeDelays[delayId];
                foreach (var skill in delaies)
                {
                    skill.Cooltime = 0;
                }
            }
        }
        public void RemoveDelay(int delayId)
        {
            m_recipeDelays.TryRemove(delayId, out _);
        }
        public void RemoveNullDelay()
        {
            long time;
            foreach (var item in m_recipeDelays)
            {
                time = item.Value.ElementAtOrDefault(0)?.Cooltime ?? 0;
                if (time == 0 || time < Utility.CurrentUnixMillisec)
                {
                    foreach (var skill in item.Value)
                    {
                        skill.Cooltime = 0;
                    }
                    m_recipeDelays.TryRemove(item.Key, out _);
                }
            }
        }
        public bool IstDisabled(int delayId)
        {
            if (!m_recipeDelays.ContainsKey(delayId)) return true;
            long delay = m_recipeDelays[delayId].ElementAtOrDefault(0)?.Cooltime ?? 0;

            if (delay < Utility.CurrentUnixMillisec) return false;

            return true;
        }
    }
}
