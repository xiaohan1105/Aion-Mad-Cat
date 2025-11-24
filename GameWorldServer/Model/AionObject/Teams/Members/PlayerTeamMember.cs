using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System;

namespace GameWorldServer.Model.AionObject.Teams.Members
{
    public class PlayerTeamMember : ITeamMember<PlayerObject>
    {
        #region Variables
        protected PlayerObject m_teamMember;
        #endregion
        #region Properties
        public uint ObjectId => m_teamMember.ObjectId;
        public string Name => m_teamMember.Name;
        public PlayerObject Object => m_teamMember;
        #endregion
        public PlayerTeamMember(PlayerObject teamMember)
        {
            m_teamMember = teamMember;
        }

        public override bool Equals(object obj)
        {
            return obj is PlayerTeamMember member &&
                   ObjectId == member.ObjectId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ObjectId);
        }
    }
}
