using GameWorldServer.Model.AionObject.Teams.Members;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using System;

namespace GameWorldServer.Model.AionObject.Teams.Party
{
    public class NpcParty : AGeneralTeam<NpcObject, NpcTeamMember>
    {
        #region Variables
        protected string m_name;
        #endregion
        #region Properties
        public override string Name => m_name;
        #endregion
        public NpcParty(uint objectId, string name) : base(objectId)
        {
            m_name = name;
        }

        public override void AddMember(NpcTeamMember member)
        {
            base.AddMember(member);
            member.Object.Party = this;
        }

        public void DoOnAllMember(Action<NpcObject> action)
        {
            foreach (var member in m_members)
            {
                if (member.Value.Object.WorldPosition.Spawned)
                    action?.Invoke(member.Value.Object);
            }
        }
    }
}
