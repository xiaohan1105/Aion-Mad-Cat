using GameWorldServer.Model.AionObject.Teams.Members;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Teams
{
    public abstract class AGeneralTeam<M, TM> : AAionObject, ITeam<M, TM> where M : AAionObject where TM : ITeamMember<M>
    {
        #region Variables
        protected readonly object m_teamlock = new object();
        protected TM m_leader;
        protected ConcurrentDictionary<uint, TM> m_members;
        #endregion
        #region Properties
        public uint TeamId => ObjectId;
        public M Leader => m_leader.Object;
        public virtual IEnumerable<TM> Members => m_members.Values;
        #endregion
        protected AGeneralTeam(uint objectId) : base(objectId)
        {
            m_members = new ConcurrentDictionary<uint, TM>();
        }
        public virtual void AddMember(TM member)
        {
            if (!m_members.ContainsKey(member.ObjectId))
                m_members.TryAdd(member.ObjectId, member);
        }

        public virtual bool ContainsMember(uint objectId) => m_members.ContainsKey(objectId);

        public virtual TM GetMember(uint objectId)
        {
            if (m_members.ContainsKey(objectId))
                return m_members[objectId];
            return default;
        }

        public virtual TM RemoveMember(uint objectId)
        {
            TM removedObject;
            m_members.TryRemove(objectId, out removedObject);
            return removedObject;
        }

        public virtual void ChangeLeader(TM newLeader)
        {
            m_leader = newLeader;
        }

        public virtual void DoAllMembers(Action<TM> action)
        {
            lock(m_teamlock)
            {
                foreach (var member in m_members)
                {
                    action?.Invoke(member.Value);
                }
            }
        }
    }
}
