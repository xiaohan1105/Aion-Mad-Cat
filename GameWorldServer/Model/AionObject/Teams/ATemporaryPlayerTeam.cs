using GameWorldServer.Model.AionObject.Teams.Enums;
using GameWorldServer.Model.AionObject.Teams.Events;
using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Teams
{
    public abstract class ATemporaryPlayerTeam<TM> : AGeneralTeam<PlayerObject, TM> where TM : ITeamMember<PlayerObject>
    {
        #region Variables
        protected LootTeamRules m_lootTeamRules;
        #endregion
        #region Properties
        public abstract TeamType TeamType { get; }
        public abstract bool IsFull { get; }
        public virtual IEnumerable<TM> OnlineMembers => m_members.Where(m => m.Value.Object.Online).Select(m => m.Value);
        public virtual int OnlineMembersCount => m_members.Where(m => m.Value.Object.Online).Count();
        public LootTeamRules LootTeamRules => m_lootTeamRules;
        #endregion
        protected ATemporaryPlayerTeam(uint objectId) : base(objectId)
        {
            m_lootTeamRules = new LootTeamRules();
        }
        public virtual void InitializeTeam(TM leader, TM member)
        {
            m_leader = leader;
            AddMember(leader);
            AddMember(member);
        }
        public void OnEvent(ITeamEvent teamEvent)
        {
            lock (m_teamlock)
            {
                if (teamEvent.CheckCondition())
                {
                    teamEvent.HandleEvent();
                }
            }
        }
    }
}
