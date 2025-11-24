using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats.Functions;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Stats.Conditions
{
    public class WeaponCondition : IStatCondition
    {
        #region Variables
        List<WeaponType> m_weapons;
        #endregion
        public WeaponCondition(WeaponType weapon) : this(new WeaponType[] { weapon })
        {

        }
        public WeaponCondition(IEnumerable<WeaponType> weapons)
        {
            m_weapons = new List<WeaponType>(weapons);
        }

        public bool Validate(CreatureStat stat, AStatFunction aStatFunction)
        {
            if(stat.Owner is PlayerObject)
            {
                return m_weapons.Contains(((PlayerObject)stat.Owner).Equipment.Items.FirstOrDefault(e => EquipmentSlot.Weapon.HasFlag(e.EquipSlot))?.Template.WeaponType ?? WeaponType.NoWeapon);
            }
            return false;
        }
    }
}
