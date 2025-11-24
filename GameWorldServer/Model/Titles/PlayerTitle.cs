using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Expirable;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Titles.Services;
using GameWorldServer.Model.Titles.Templates;
using System;
using System.Linq;

namespace GameWorldServer.Model.Titles
{
    public class PlayerTitle : IStatOwner, IExpirable
    {
        #region Variables
        protected DBPlayerTitle m_dBPlayerTitle;
        protected TitleTemplate m_template;
        #endregion
        #region Properties
        public DBPlayerTitle DBPlayerTitle => m_dBPlayerTitle;
        public uint PlayerId => m_dBPlayerTitle.PlayerId;
        public short Id => m_dBPlayerTitle.Id;
        public DateTime? DispearTime => m_dBPlayerTitle.DispearTime;
        public int RemainingTime => (DispearTime.HasValue && DispearTime != DateTime.MinValue) ? (DispearTime.Value - DateTime.Now).Seconds : 0;
        public TitleTemplate Template => m_template;
        public DateTime ExpireTime => m_dBPlayerTitle.DispearTime.Value;
        public bool CanExpireNow => true;
        #endregion
        public PlayerTitle(DBPlayerTitle dBPlayerTitle)
        {
            m_dBPlayerTitle = dBPlayerTitle;
            m_template = DataManager.Instance.TitleTemplates[m_dBPlayerTitle.Id];
        }
        public PlayerTitle(uint playerId, TitleTemplate template, DateTime? dispearTime)
        {
            m_dBPlayerTitle = new DBPlayerTitle(playerId, (short)template.Id, dispearTime);
            m_template = template;
        }
        public void ApplyBonus(PlayerObject player)
        {
            if (PlayerId != player.ObjectId) return;
            player.CreatureStats.AddStat(this, m_template.BonusAttrs.Select(b => b.Function));
        }
        public void UnapplyBonus(PlayerObject player)
        {
            if (PlayerId != player.ObjectId) return;
            player.CreatureStats.RemoveStat(this);
        }

        public void ExpireEnd(PlayerObject player)
        {
            TitleService.RemoveTitle(player, Id);
        }
    }
}
