using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats.Functions;

namespace GameWorldServer.Model.Stats.Conditions
{
    public class ShieldCondition : IStatCondition
    {
        public bool Validate(CreatureStat stat, AStatFunction aStatFunction)
        {
            if (stat.Owner is PlayerObject)
            {
                return ((PlayerObject)stat.Owner).Equipment.SubHandWeapon?.Template.IsShield ?? false;
            }
            return false;
        }
    }
}
