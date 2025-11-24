using Common.Network.Packets.Aion;
using GameWorldServer.Data;
using GameWorldServer.Model.Rankings.Abyss;
using GameWorldServer.Model.Rankings.Abyss.Enums;
using GameWorldServer.Model.Rankings.Abyss.Templates;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbyssRank : ServerPacket
    {
        public override void WritePacket()
        {
            var player = Connection.AionConnection().Player;
            var abyssRank = player.AbyssRank;

            WriteLong(abyssRank.AbyssPoint);
            WriteInt(abyssRank.GloryPoint);
            WriteInt((int)abyssRank.Rank);
            WriteInt((int)abyssRank.TopRank);

            int percent = 0;
            var template = DataManager.Instance.AbyssRanks.GetAbyssRankTemplate(abyssRank.Rank == AbyssRankType.ArmyGovernor ? abyssRank.Rank : abyssRank.Rank + 1, player.Race);
            if (abyssRank.Rank <= AbyssRankType.SoldierRank1)
                percent = (int)(100 * abyssRank.AbyssPoint / template.RequirePoint);
            else if (abyssRank.Rank <= AbyssRankType.ArmyGovernor)
                percent = 100 * abyssRank.GloryPoint / template.RequirePointGp;

            WriteInt(percent);

            WriteInt(abyssRank.KillCount);
            WriteInt(1);//Max rank?

            WriteInt(abyssRank.DailyKillCount);
            WriteLong(abyssRank.DailyAbyssPoint);
            WriteInt(abyssRank.DailyGloryPoint);

            WriteInt(abyssRank.WeeklyKillCount);
            WriteLong(abyssRank.WeeklyAbyssPoint);
            WriteInt(abyssRank.WeeklyGloryPoint);

            WriteInt(abyssRank.LastKillCount);
            WriteLong(abyssRank.LastAbyssPoint);
            WriteInt(abyssRank.LastGloryPoint);

            WriteInt(0);//unk
            WriteInt(0);//unk
            WriteByte(0);//unk
        }
    }
}
