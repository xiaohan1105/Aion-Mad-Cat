using GameWorldServer.Model.Stats.Functions;

namespace GameWorldServer.Model.Stats.Conditions
{
    public interface IStatCondition
    {
        public bool Validate(CreatureStat stat, AStatFunction aStatFunction);
    }
}
