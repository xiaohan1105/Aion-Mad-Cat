using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats.Containers;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Time.Services;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerStats : ServerPacket
    {
        PlayerObject m_player;

        public override void WritePacket()
        {
            m_player = ((AionClientConnection)Connection).Player;
            PlayerStats playerStats = m_player.PlayerStats;
            WriteUInt(m_player.ObjectId);// Player ObjectId

            WriteInt(GameTimeService.Instance.Time);// Minutes since 1/1/00 00:00:00

            WriteShort(playerStats.Strength.Base);// [base power]
            WriteShort(playerStats.Vitality.Base);// [base health]
            WriteShort(playerStats.Dextelity.Base);// [base accuracy]
            WriteShort(playerStats.Agility.Base);// [base agility]
            WriteShort(playerStats.Knowledge.Base);// [base knowledge]
            WriteShort(playerStats.Will.Base);// [base will]

            WriteShort(playerStats.WaterResist.Value);// [current water]
            WriteShort(playerStats.AirResist.Value);// [current wind]
            WriteShort(playerStats.EarthResist.Value);// [current earth]
            WriteShort(playerStats.FireResist.Value);// [current fire]
            WriteShort(playerStats.LightResist.Value);// [current light resistance]
            WriteShort(playerStats.DarkResist.Value);// [current dark resistance]

            WriteShort(m_player.Level);// [level] _player.Level
            WriteShort(0);// [unk]
            WriteShort(0);// [unk]
            WriteShort(0);// [unk]
            WriteLong(m_player.ExperienceNeed);// [xp still next lv]
            WriteLong(m_player.ExperienceRecoverable);// [recoverable exp]
            WriteLong(m_player.ExperienceShow);// [current xp]
            WriteInt(0);// [unk]

            WriteInt(playerStats.MaxHealthPoint.Value);// [max hp]
            WriteInt(playerStats.HealthPoint);// [current hp]
            WriteInt(playerStats.MaxManaPoint.Value);// [max mana]
            WriteInt(playerStats.ManaPoint);// [current mana]
            WriteShort(playerStats.MaxDamagePoint.Base);// [max dp]
            WriteShort(playerStats.DamagePoint);// [current dp]
            WriteInt(playerStats.MaxFlyPoint.Value);// [max fly time]
            WriteInt(playerStats.FlyPoint);// [current fly time]
            WriteShort((short)m_player.FlyState);// [fly state]

            WriteShort(playerStats.MainHandPhysicalAttack.Value);// [current main hand attack]
            WriteShort(playerStats.SubHandPhysicalAttack.Value);// [off hand attack]
            WriteShort(0);// 5.0 NA MAGE LVL 1 (73 or 0)
            WriteInt(playerStats.PhysicalDefend.Value);// [current pdef]

            switch (m_player.Equipment.MainHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon)
            {
                case WeaponType.Book:
                case WeaponType.Orb:
                case WeaponType.Revorver:
                case WeaponType.Cannon:
                case WeaponType.Harp:
                case WeaponType.KeyBlade:
                    WriteShort(playerStats.MainHandMagicalAttack.Value);
                    break;
                default:
                    WriteShort(playerStats.MainHandPhysicalAttack.Value);
                    break;
            }
            switch (m_player.Equipment.SubHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon)
            {
                case WeaponType.Book:
                case WeaponType.Orb:
                case WeaponType.Revorver:
                case WeaponType.Cannon:
                case WeaponType.Harp:
                case WeaponType.KeyBlade:
                    WriteShort(playerStats.SubHandMagicalAttack.Value);
                    break;
                default:
                    WriteShort(playerStats.SubHandPhysicalAttack.Value);
                    break;
            }


            WriteInt(playerStats.MagicalDefend.Value); // [Current magic def]
            WriteShort(playerStats.MagicalResist.Value);// [current mres]
            WriteShort(playerStats.MainHandMagicalAttack.Value);// current magical crit resist?

            WriteFloat(playerStats.AttackRange.Value / 1000f);// attack range
            WriteShort(playerStats.AttackDelay.Value);// attack speed
            WriteShort(playerStats.Dodge.Value);// [current dodge]
            WriteShort(playerStats.Parry.Value);// [current parry]
            WriteShort(playerStats.Block.Value);// [current block]

            WriteShort(playerStats.MainHandPhysicalCritical.Value);// [current main hand crit rate]
            WriteShort(playerStats.SubHandPhysicalCritical.Value);// [current off hand crit rate]
            WriteShort(playerStats.MainHandPhysicalAccuracy.Value);// [current main_hand_accuracy]
            WriteShort(playerStats.SubHandPhysicalAccuracy.Value);// [current off_hand_accuracy]

            WriteShort(3);// [unk]
            WriteShort(playerStats.MagicalAccuracy.Value);// [current magic accuracy]
            WriteShort(playerStats.MagicalCritical.Value);// [current crit spell]
            WriteShort(0);
            WriteFloat(playerStats.CastingSpeed);// [current casting speed]
            WriteShort(playerStats.CancelLevel.Value); // [current cancel_Level]
            WriteShort(playerStats.Concentration.Value);// [current concetration]
            WriteShort(playerStats.MagicalSkillBoost.Value);// [current magic boost]
            WriteShort(playerStats.MagicalSkillBoostResist.Value);// [current magic suppression]
            WriteShort(playerStats.HealSkillBoost.Value);// [current heal_boost]
            WriteShort(0);

            WriteShort(playerStats.PhysicalCriticalReduceRate.Value); // [current strike resist]
            WriteShort(playerStats.MagicalCriticalReduceRate.Value);// [current spell resist]
            WriteShort(playerStats.PhysicalCriticalDamageReduce.Value);// [current strike fortitude]
            WriteShort(playerStats.MagicalCriticalDamageReduce.Value);// [current spell fortitude]
            WriteInt(m_player.Inventory.Limit);
            WriteInt(m_player.Inventory.Size);
            WriteLong(0);
            WriteInt((int)m_player.PlayerClass);// [Player Class id]

            WriteShort(m_player.ClientSetting.Display);
            WriteShort((short)m_player.ClientSetting.Deny);
            WriteInt(0);
            WriteLong(playerStats.ReposteEnergy);
            WriteLong(playerStats.MaxReposteEnergy.Value);
            WriteInt(0x00);
            WriteFloat(playerStats.CastingTime.Base);// Default Base Casting Speed
            WriteLong(0);
            WriteLong(playerStats.GoldenEnergy);
            WriteLong(playerStats.GrowthEnergy);
            WriteLong(playerStats.SilverEnergy);

            WriteShort(playerStats.HighStrength.Bonus);// [bonus high power]
            WriteShort(playerStats.HighVitality.Bonus);// [bonus high health]
            WriteShort(playerStats.HighDextelity.Bonus);// [bonus high accuracy]
            WriteShort(playerStats.HighAgility.Bonus);// [bonus high agility]
            WriteShort(playerStats.HighKnowledge.Bonus);// [bonus high knowledge]
            WriteShort(playerStats.HighWill.Bonus);// [bonus high will]

            WriteInt(0);// PS = 2000
            WriteShort(playerStats.HighStrength.Base);// [base high power]
            WriteShort(playerStats.HighVitality.Base);// [base high health]
            WriteShort(playerStats.HighDextelity.Base);// [base high accuracy]
            WriteShort(playerStats.HighAgility.Base);// [base high agility]
            WriteShort(playerStats.HighKnowledge.Base);// [base high knowledge]
            WriteShort(playerStats.HighWill.Base);// [base high will]

            WriteShort(playerStats.WaterResist.Base);// [base water res]
            WriteShort(playerStats.AirResist.Base);// [base air res]
            WriteShort(playerStats.EarthResist.Base);// [base earth resist]
            WriteShort(playerStats.FireResist.Base);// [base fire res]
            WriteShort(playerStats.LightResist.Base);// [base light resistance]
            WriteShort(playerStats.DarkResist.Base);// [base dark resistance]
            
            WriteInt(playerStats.MaxHealthPoint.Base);// [base hp]
            WriteInt(playerStats.MaxManaPoint.Base);// [base mana]
            WriteShort(playerStats.MaxDamagePoint.Base);// [base dp]
            WriteShort(0);// unk
            WriteInt(playerStats.MaxFlyPoint.Base);// [fly time]

            WriteShort(playerStats.MainHandPhysicalAttack.Base);// [base main hand attack]
            WriteShort(playerStats.SubHandPhysicalAttack.Base);// [base off hand attack]

            WriteShort(playerStats.MainHandMagicalAttack.Base);
            WriteShort(playerStats.SubHandMagicalAttack.Base);

            WriteInt(playerStats.PhysicalDefend.Base); // [base pdef]
            WriteInt(playerStats.MagicalDefend.Base);// [base magic def]
            WriteShort(playerStats.MagicalResist.Base);// [base magic resist]
            WriteShort(playerStats.MainHandMagicalAttack.Base); // [unk 5.4] characterStats.MainHandMagicalAttack.Base
            WriteFloat(playerStats.AttackRange.Base / 1000f);// [base attack range]
            WriteShort(playerStats.Dodge.Base);// [base evasion]
            WriteShort(playerStats.Parry.Base);// [base parry]
            WriteShort(playerStats.Block.Base);// [base block]
            WriteShort(playerStats.MainHandPhysicalCritical.Base);// [base main hand crit rate]
            WriteShort(playerStats.SubHandPhysicalCritical.Base);// [base sub hand crit rate]
            WriteShort(playerStats.MagicalCritical.Base);// [base magical crit rate]
            WriteShort(playerStats.GetStat(StatType.BlockPenetration).Base);
            WriteShort(playerStats.MainHandPhysicalAccuracy.Base);// [base main hand accuracy]
            WriteShort(playerStats.SubHandPhysicalAccuracy.Base);// [base sub hand accuracy]
            WriteShort(3);
            WriteShort(playerStats.MagicalAccuracy.Base);// [base magic accuracy]
            WriteShort(playerStats.Concentration.Base);// [base concentration]
            WriteShort(playerStats.MagicalSkillBoost.Base);// [base magic boost]
            WriteShort(playerStats.MagicalSkillBoostResist.Base); // [base magic suppression]
            WriteShort(playerStats.HealSkillBoost.Base);// [base healboost]
            WriteShort(0);
            WriteShort(playerStats.PhysicalCriticalReduceRate.Base);// [base strike resist]
            WriteShort(playerStats.MagicalCriticalReduceRate.Base);// [base spell resist]
            WriteShort(playerStats.PhysicalCriticalDamageReduce.Base);// [base strike fortitude]
            WriteShort(playerStats.MagicalCriticalDamageReduce.Base);// [base spell fortitude]
        }
    }
}
