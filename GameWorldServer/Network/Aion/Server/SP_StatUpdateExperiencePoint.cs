using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_StatUpdateExperiencePoint : ServerPacket
    {
        public override void WritePacket()
        {
            var player = Connection.AionConnection().Player;
            WriteLong(player.ExperienceShow);
            WriteLong(player.ExperienceRecoverable);
            WriteLong(player.ExperienceNeed);

            WriteLong(0);//CurrentReposteEnergy
            WriteLong(0);//MaxReposteEnergy
            WriteLong(0);//GoldenStarEnergy
            WriteLong(0);//GrowthEnergy
        }
    }
}
