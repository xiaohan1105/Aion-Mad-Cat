using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;

namespace GameWorldServer.Model.AionObject.Teams.Members
{
    public class NpcTeamMember : ITeamMember<NpcObject>
    {
        #region Variables
        protected NpcObject m_teamMember;
        #endregion
        #region Properties
        public uint ObjectId => m_teamMember.ObjectId;
        public string Name => m_teamMember.Name;
        public NpcObject Object => m_teamMember;
        #endregion
        public NpcTeamMember(NpcObject teamMember)
        {
            m_teamMember = teamMember;
        }
    }
}
