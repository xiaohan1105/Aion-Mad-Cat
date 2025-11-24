using System;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums
{
    [Flags]
    public enum PlayerClass : byte
    {
        [XmlEnum("warrior")]
        Warrior = 0,
        /// <summary>
        /// Gladiator
        /// </summary>
        [XmlEnum("fighter")]
        Fighter = 1,
        /// <summary>
        /// Templar
        /// </summary>
        [XmlEnum("knight")]
        Knight = 2,
        [XmlEnum("scout")]
        Scout = 3,
        [XmlEnum("assassin")]
        Assassin = 4,
        [XmlEnum("ranger")]
        Ranger = 5,
        [XmlEnum("mage")]
        Mage = 6,
        /// <summary>
        /// Sorcerer
        /// </summary>
        [XmlEnum("wizard")]
        Wizard = 7,
        /// <summary>
        /// Spiritmaster
        /// </summary>
        [XmlEnum("elementallist")]
        Elementallist = Elementalist,
        /// <summary>
        /// Spiritmaster
        /// </summary>
        [XmlEnum("elementalist")]
        Elementalist = 8,
        /// <summary>
        /// Priest
        /// </summary>
        [XmlEnum("cleric")]//Stupid NC
        Cleric = 9,
        /// <summary>
        /// Cleric
        /// </summary>
        [XmlEnum("priest")]//Stupid NC
        Priest = 10,
        [XmlEnum("chanter")]
        Chanter = 11,
        [XmlEnum("engineer")]
        Engineer = 12,
        [XmlEnum("rider")]
        Rider = 13,
        [XmlEnum("gunner")]
        Gunner = 14,
        [XmlEnum("artist")]
        Artist = 15,
        [XmlEnum("bard")]
        Bard = 16,
        [XmlEnum("painter")]
        Painter = 17,
        [XmlEnum("all")]
        All,
        None = 0xFF,
    }

    public static class PlayerClassFunction
    {
        public static bool IsStarter(this PlayerClass playerClass)
        {
            switch (playerClass)
            {
                case PlayerClass.Warrior:
                case PlayerClass.Scout:
                case PlayerClass.Mage:
                case PlayerClass.Cleric:
                case PlayerClass.Engineer:
                case PlayerClass.Artist:
                    return true;
                default:
                    return false;
            }
        }
        public static PlayerClass GetStarterClass(this PlayerClass playerClass)
        {
            switch (playerClass)
            {
                case PlayerClass.Fighter:
                case PlayerClass.Knight:
                    return PlayerClass.Warrior;
                case PlayerClass.Assassin:
                case PlayerClass.Ranger:
                    return PlayerClass.Scout;
                case PlayerClass.Wizard:
                case PlayerClass.Elementalist:
                    return PlayerClass.Mage;
                case PlayerClass.Priest:
                case PlayerClass.Chanter:
                    return PlayerClass.Cleric;
                case PlayerClass.Rider:
                case PlayerClass.Gunner:
                    return PlayerClass.Engineer;
                case PlayerClass.Bard:
                    return PlayerClass.Artist;
                default:
                    return playerClass;
            }
        }
    }
}
