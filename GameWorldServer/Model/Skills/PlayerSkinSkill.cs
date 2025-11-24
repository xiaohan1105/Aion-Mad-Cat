using Common.Utilities;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Expirable;
using GameWorldServer.Model.Skills.Services;
using System;

namespace GameWorldServer.Model.Skills
{
    public class PlayerSkinSkill : IExpirable
    {
        #region Variables
        protected DBPlayerSkinSkill m_dBPlayerSkinSkill;
        #endregion
        #region Properties
        public DBPlayerSkinSkill DBPlayerSkinSkill => m_dBPlayerSkinSkill;
        public uint PlayerId => m_dBPlayerSkinSkill.PlayerId;
        public short Id => m_dBPlayerSkinSkill.Id;
        public bool Active { get => m_dBPlayerSkinSkill.Active; set => m_dBPlayerSkinSkill.Active = value; }
        public DateTime? DispearTime { get => m_dBPlayerSkinSkill?.DispearTime; set => m_dBPlayerSkinSkill.DispearTime = value; }
        public int RemainingTime => m_dBPlayerSkinSkill.PersistentState == Common.Database.PersistentState.Deleted ? -1 : (DispearTime.HasValue && DispearTime != DateTime.MinValue) ? DispearTime.Value.ToUnixSec() : 0;

        public DateTime ExpireTime => DispearTime.Value;

        public bool CanExpireNow => true;
        #endregion
        public PlayerSkinSkill(DBPlayerSkinSkill dBPlayerSkinSkill)
        {
            m_dBPlayerSkinSkill = dBPlayerSkinSkill;
        }
        public PlayerSkinSkill(uint playerId, short id, bool active, DateTime? expireTime = null) : this(new DBPlayerSkinSkill(playerId, id, active, expireTime))
        {

        }

        public void ExpireEnd(PlayerObject player)
        {
            SkillService.RemoveSkinSkill(player, Id);
        }
    }
}
