using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats.Functions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Stats.Conditions
{
    public class ArmorCondition : IStatCondition
    {
        #region Variables
        List<ArmorType> m_armors;
        #endregion
        public ArmorCondition(ArmorType armor) : this(new ArmorType[] { armor })
        {

        }
        public ArmorCondition(IEnumerable<ArmorType> armors)
        {
            m_armors = new List<ArmorType>(armors);
        }

        public bool Validate(CreatureStat stat, AStatFunction aStatFunction)
        {
            if (stat.Owner is PlayerObject)
            {
                return m_armors.Contains(((PlayerObject)stat.Owner).Equipment.Items.FirstOrDefault(e => EquipmentSlot.Armors.HasFlag(e.EquipSlot))?.Template.ArmorType ?? ArmorType.NoArmor);
            }
            return false;
        }
    }
}
