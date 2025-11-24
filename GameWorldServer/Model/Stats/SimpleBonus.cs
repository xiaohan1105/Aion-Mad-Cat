using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Stats
{
    public class SimpleBonus
    {
        public StatType Name { get; set; }
        public int Value { get; set; }
        public bool Percent { get; set; }
    }
}
