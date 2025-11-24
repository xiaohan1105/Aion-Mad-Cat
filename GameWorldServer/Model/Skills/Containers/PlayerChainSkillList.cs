using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.Skills.Containers
{
    public class PlayerChainSkillList
    {
        #region Variables
        protected Dictionary<string, PlayerChainSkill> m_multiSkills;
        protected PlayerChainSkill m_chainSkill;
        #endregion
        public PlayerChainSkillList()
        {
            m_multiSkills = new Dictionary<string, PlayerChainSkill>();
            m_chainSkill = new PlayerChainSkill();
        }
        public byte GetChainCount(PlayerObject player, ushort delayId, string categoryName, bool pre = false)
        {
            if (categoryName == null) return 0;

            var nullTime = player.SkillList.GetDelay(delayId);
            if (m_multiSkills.ContainsKey(categoryName))
            {
                var chain = m_multiSkills[categoryName];
                byte count = chain.Count;
                if (chain.UseTime <= nullTime && DateTime.Now >= nullTime)
                {
                    chain.Count = 0;
                }
                if (pre) return count;
                return chain.Count;
            }
            else if (m_chainSkill.CategoryName == categoryName)
            {
                return m_chainSkill.Count;
            }
            return 0;
        }
        public void AddChainSkill(string categoryName, bool multiCasting)
        {
            if (multiCasting)
            {
                if (m_multiSkills.ContainsKey(categoryName))
                {
                    var chain = m_multiSkills[categoryName];
                    chain.Count++;
                    chain.UseTime = DateTime.Now;
                }
                else
                {
                    m_multiSkills.Add(categoryName, new PlayerChainSkill(categoryName, (byte)(multiCasting ? 1 : 0), DateTime.Now));
                }
            }
            else
            {
                m_chainSkill.UpdateChainSkill(categoryName);
            }
        }
        public bool IsEnabled(string categoryName, int chainTime)
        {
            DateTime useTime = DateTime.MinValue;
            if (m_multiSkills.ContainsKey(categoryName))
            {
                useTime = m_multiSkills[categoryName].UseTime;
            }
            else if (m_chainSkill.CategoryName == categoryName)
            {
                useTime = m_chainSkill.UseTime;
            }
            return useTime.AddMilliseconds(chainTime) >= DateTime.Now;
        }
    }
}
