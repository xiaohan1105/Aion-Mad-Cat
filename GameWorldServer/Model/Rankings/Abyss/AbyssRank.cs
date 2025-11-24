using Common.Models.Enums;
using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Rankings.Abyss.Enums;
using GameWorldServer.Model.Rankings.Abyss.Templates;
using System;

namespace GameWorldServer.Model.Rankings.Abyss
{
    public class AbyssRank : IComparable
    {
        #region Variables
        protected int m_rankPosition;
        protected int m_oldRankPosition;
        protected DBAbyssRank m_dBAbyssRank;
        #endregion
        #region Properties
        public DBAbyssRank DBAbyssRank => m_dBAbyssRank;
        public uint PlayerId => m_dBAbyssRank.PlayerId;
        public Race Race => m_dBAbyssRank.Race;
        public Gender Gender => m_dBAbyssRank.Gender;
        public PlayerClass Class => m_dBAbyssRank.Class;
        public string Name => m_dBAbyssRank.Name;
        public string GuildName => m_dBAbyssRank.GuildName;
        public long Experience => m_dBAbyssRank.Experience;
        public byte Level => m_dBAbyssRank.Level;
        public int RankPosition { get => m_rankPosition; set => m_rankPosition = value; }
        public int OldRankPosition { get => m_oldRankPosition; set => m_oldRankPosition = value; }
        public int KillCount { get => m_dBAbyssRank.KillCount; set => m_dBAbyssRank.KillCount = value; }
        public long AbyssPoint { get => m_dBAbyssRank.AbyssPoint; set => m_dBAbyssRank.AbyssPoint = value; }
        public int GloryPoint { get => m_dBAbyssRank.GloryPoint; set => m_dBAbyssRank.GloryPoint = value; }
        public AbyssRankType Rank { get => m_dBAbyssRank.Rank; set => m_dBAbyssRank.Rank = value; }
        public AbyssRankType TopRank { get => m_dBAbyssRank.TopRank; set => m_dBAbyssRank.TopRank = value; }
        public int DailyKillCount { get => m_dBAbyssRank.DailyKillCount; set => m_dBAbyssRank.DailyKillCount = value; }
        public long DailyAbyssPoint { get => m_dBAbyssRank.DailyAbyssPoint; set => m_dBAbyssRank.DailyAbyssPoint = value; }
        public int DailyGloryPoint { get => m_dBAbyssRank.DailyGloryPoint; set => m_dBAbyssRank.DailyGloryPoint = value; }
        public int WeeklyKillCount { get => m_dBAbyssRank.WeeklyKillCount; set => m_dBAbyssRank.WeeklyKillCount = value; }
        public long WeeklyAbyssPoint { get => m_dBAbyssRank.WeeklyAbyssPoint; set => m_dBAbyssRank.WeeklyAbyssPoint = value; }
        public int WeeklyGloryPoint { get => m_dBAbyssRank.WeeklyGloryPoint; set => m_dBAbyssRank.WeeklyGloryPoint = value; }
        public int LastKillCount { get => m_dBAbyssRank.LastKillCount; set => m_dBAbyssRank.LastKillCount = value; }
        public long LastAbyssPoint { get => m_dBAbyssRank.LastAbyssPoint; set => m_dBAbyssRank.LastAbyssPoint = value; }
        public int LastGloryPoint { get => m_dBAbyssRank.LastGloryPoint; set => m_dBAbyssRank.LastGloryPoint = value; }
        #endregion
        public AbyssRank(DBAbyssRank dBAbyssRank)
        {
            m_dBAbyssRank = dBAbyssRank;
        }

        public AbyssRank(uint playerId) : this(new DBAbyssRank(playerId))
        {

        }
        public int CompareTo(object obj)
        {
            if (Rank <= AbyssRankType.SoldierRank1)
                return -AbyssPoint.CompareTo(((AbyssRank)obj).AbyssPoint);
            return -GloryPoint.CompareTo(((AbyssRank)obj).GloryPoint);
        }
    }
}
