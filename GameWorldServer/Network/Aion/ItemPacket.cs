using Common.Models.Colors;
using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion
{
    public class ItemPacket
    {
        #region Variables
        protected readonly PlayerObject m_player;
        protected readonly ItemObject m_item;
        protected List<ItemBlobEntry> m_itemBlobEntries;
        #endregion
        #region Propeties
        protected short Count => (short)m_itemBlobEntries.Count;
        protected short Size => (short)m_itemBlobEntries.Sum(i => i.Size + 1);
        #endregion
        public ItemPacket(PlayerObject player, ItemObject item)
        {
            m_player = player;
            m_item = item;
            m_itemBlobEntries = new List<ItemBlobEntry>();
        }
        public void WriteBlob(ServerPacket packet)
        {
            packet.WriteShort(Size);
            foreach (var item in m_itemBlobEntries)
            {
                item.WriteBlob(packet, true);
            }
        }
        public ItemBlobEntry Add(ItemBlobType type, AStatFunction modifire = default)
        {
            ItemBlobEntry ent = null;
            switch (type)
            {
                case ItemBlobType.GeneralInfo:
                    ent = new GeneralInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.WeaponInfo:
                    ent = new WeaponInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.ArmorInfo:
                    ent = new ArmorInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.ShieldInfo:
                    ent = new ShieldInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.AccessoryInfo:
                    ent = new AccessoryInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.ArrowInfo:
                    ent = new EquippedSlotBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.EquippedSlot:
                    ent = new EquippedSlotBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.StigmaInfo:
                    ent = new EquippedSlotBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.StigmaShardInfo:
                    ent = new EquippedSlotBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.IdentificationInfo:
                    ent = new IdentificationInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.PolishInfo:
                    ent = new PolishInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.PackInfo:
                    ent = new PackInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.PlumeInfo:
                    ent = new PlumeInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.BraceletInfo:
                    ent = new BraceletInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.BonusInfo:
                    ent = new BonusInfoBlobEntry(m_player, m_item, modifire);
                    break;
                case ItemBlobType.ManaStoneInfo:
                    ent = new ManaStoneInfoBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.WingInfo:
                    ent = new EquippedSlotBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.CompositeItem:
                    ent = new CompositeItemBlobEntry(m_player, m_item);
                    break;
                case ItemBlobType.ConditioningInfo:
                    ent = new EquippedSlotBlobEntry(m_player, m_item);
                    break;
            }
            if (ent != null)
                m_itemBlobEntries.Add(ent);
            return ent;
        }
        public static ItemPacket CreateItemPacket(PlayerObject player, ItemObject item)
        {
            ItemPacket itemInfo = new ItemPacket(player, item);
            Model.AionObject.Items.Templates.ItemTemplate template = item.Template;

            if (template.IsTwoHandWeapon)
            {
                itemInfo.Add(ItemBlobType.CompositeItem);
            }

            if (template.EquipmentSlots != EquipmentSlot.None || item.EquipSlot != EquipmentSlot.None || template.Authorizenable || template.Enchantable)
            {
                itemInfo.Add(ItemBlobType.EquippedSlot);

                if (template.EquipmentSlots == EquipmentSlot.None) goto SkipEquipInfo;

                if (EquipmentSlot.ArmorsWithoutHelmet.HasFlag(item.EquipSlot) || EquipmentSlot.Wings.HasFlag(item.EquipSlot))
                {
                    itemInfo.Add(ItemBlobType.ArmorInfo);
                }
                else if (EquipmentSlot.EitherHand.HasFlag(item.EquipSlot) || EquipmentSlot.EitherOffHand.HasFlag(item.EquipSlot))
                {
                    itemInfo.Add(ItemBlobType.WeaponInfo);
                }
                else if (EquipmentSlot.Accessory.HasFlag(item.EquipSlot) || EquipmentSlot.EitherBattery.HasFlag(item.EquipSlot) || item.EquipSlot.HasFlag(EquipmentSlot.Head))
                {
                    itemInfo.Add(ItemBlobType.AccessoryInfo);
                }
                if (template.IsShield) itemInfo.Add(ItemBlobType.ShieldInfo);

                SkipEquipInfo:

                itemInfo.Add(ItemBlobType.ManaStoneInfo);
                itemInfo.Add(ItemBlobType.IdentificationInfo);//TODO IdentificationInfo

                if (template.CanPolish) itemInfo.Add(ItemBlobType.PolishInfo);

                itemInfo.Add(ItemBlobType.PackInfo);

                if (template.EquipmentSlots == EquipmentSlot.Plume) itemInfo.Add(ItemBlobType.PlumeInfo);
                if (template.EquipmentSlots == EquipmentSlot.Bracelet) itemInfo.Add(ItemBlobType.BraceletInfo);

                foreach (var modifire in item.AllBonuses)
                {
                    itemInfo.Add(ItemBlobType.BonusInfo, modifire);
                }
            }
            itemInfo.Add(ItemBlobType.GeneralInfo);
            return itemInfo;
        }
        public static ItemBlobEntry CreateSinglePacket(PlayerObject player, ItemObject item, ItemBlobType type)
        {
            ItemPacket itemInfo = new ItemPacket(player, item);
            ItemBlobEntry itemBlob = null;
            if (type != ItemBlobType.BonusInfo)
            {
                itemBlob = itemInfo.Add(type);
            }
            return itemBlob;
        }
    }
    public abstract class ItemBlobEntry
    {
        readonly ItemBlobType m_type;
        protected readonly PlayerObject m_owner;
        protected readonly ItemObject m_item;

        protected ItemBlobEntry(ItemBlobType type, PlayerObject owner, ItemObject item)
        {
            m_type = type;
            m_owner = owner;
            m_item = item;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="packet"></param>
        /// <param name="typeId">Write type id to packet</param>
        public void WriteBlob(ServerPacket packet, bool typeId = false)
        {
            if (typeId)
                packet.WriteByte((byte)m_type);
            WriteData(packet);
        }
        public abstract void WriteData(ServerPacket packet);
        public abstract int Size { get; }
    }
    public enum ItemBlobType : int
    {
        GeneralInfo = 0x00,
        WeaponInfo = 0x01,
        ArmorInfo = 0x02,
        ShieldInfo = 0x03,
        AccessoryInfo = 0x04,
        ArrowInfo = 0x05,
        EquippedSlot = 0x06,
        StigmaInfo = 0x07,
        StigmaShardInfo = 0x08,
        IdentificationInfo = 0x10,
        PolishInfo = 0x11,
        PackInfo = 0x12,
        PlumeInfo = 0x13,
        BraceletInfo = 0x14,
        BonusInfo = 0x0A,
        ManaStoneInfo = 0x0B,
        WingInfo = 0x0D,
        CompositeItem = 0x0E,
        ConditioningInfo = 0x0F,
    }
    public class EquippedSlotBlobEntry : ItemBlobEntry
    {
        public EquippedSlotBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.EquippedSlot, owner, item)
        {
        }

        public override int Size => 8;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteLong((long)m_item.EquipSlot);
        }
    }
    public class ManaStoneInfoBlobEntry : ItemBlobEntry
    {
        public ManaStoneInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.ManaStoneInfo, owner, item)
        {
        }

        public override int Size => 187;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteBool(m_item.SoulBound);
            packet.WriteByte(m_item.EnchantLevel);
            packet.WriteInt(m_item.ModelTemplate.Id);
            packet.WriteByte(m_item.OptionSlotBonus);
            packet.WriteByte(m_item.MaxEnchantBonus);

            byte count = 0;
            foreach (var stone in m_item.Manastones)
            {
                if (count == 6) break;
                packet.WriteInt(stone?.Template.Id ?? 0);
                count++;
            }
            if (count < 6)
                packet.Skip((6 - count) * 4);

            //GodStone
            packet.WriteInt(m_item.Godstone?.TemplateId ?? 0);

            //Color
            packet.WriteBool(m_item.Dyed);
            packet.WriteColor(m_item.Color);
            packet.WriteInt(0);
            packet.WriteInt(m_item.ColorExpires != null ? m_item.ColorExpires.Value.ToUnixSec() : 0);

            //Idian
            packet.WriteInt(m_item.Idianstone?.Template.Id ?? 0);//template id
            packet.WriteByte(m_item.Idianstone?.GroupId ?? 0);//group id

            packet.WriteByte(m_item.AuthorizeLevel);

            packet.WriteInt(0);
            packet.WriteInt(0);
            packet.WriteInt(0);
            packet.WriteInt(0);
            packet.WriteShort(0);

            //Rage stat values info
            if (m_item.Template.IsPlume)
            {
                count = 0;
                foreach (var stat in m_item.EnchantmentBonuses)
                {
                    if (count == 8) break;
                    packet.WriteInt((int)stat.EnchantmentStatType);
                    packet.WriteInt(stat.Value);
                    count++;
                }
                if (count < 8)
                    packet.Skip((8 - count) * 8);
            }
            else packet.Skip(64);

            packet.WriteInt(0);
            packet.WriteInt(0);
            packet.WriteInt(0);
            packet.WriteInt(0);
            packet.WriteInt(0);

            #region Enchant skills
            packet.WriteBool(m_item.HasEnchantSkills);
            if (m_item.HasEnchantSkills)
            {
                for (int i = 0; i < 3; i++)
                {
                    packet.WriteInt(m_item.ExceedSkills[i]);
                }
            }
            else
            {
                packet.Skip(12);
            }
            #endregion

            packet.WriteInt(0);// Collective skill not implement in client!
            packet.WriteInt(m_item.EnchantSkillBoostId);// Bonus Plus Buff skill id
            packet.WriteInt(m_item.EnchantSkillBoostLvl);// Bonus Plus Buff skill level
            packet.WriteInt(0);// Luna Reskin
            packet.WriteByte(m_item.ReductLevel);// Reduction Level
        }
    }
    public class PackInfoBlobEntry : ItemBlobEntry
    {
        public PackInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.PackInfo, owner, item)
        {
        }

        public override int Size => 1;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteByte(0);
        }
    }
    public class GeneralInfoBlobEntry : ItemBlobEntry
    {
        public GeneralInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.GeneralInfo, owner, item)
        {
        }

        public override int Size => 31 + m_item.CreatorName.Length * 2 + 2;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteUShort(m_item.Template.Mask);
            packet.WriteLong(m_item.Count);
            packet.WriteString(m_item.CreatorName);
            packet.WriteByte(0);
            packet.WriteInt(0);//Experie Time
            packet.WriteInt(0);
            packet.WriteInt(0);//Temporary Exchange
            packet.WriteInt(0);
            packet.WriteShort(0);
            packet.WriteShort(18);
        }
    }
    public class CompositeItemBlobEntry : ItemBlobEntry
    {
        public CompositeItemBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.CompositeItem, owner, item)
        {
        }

        public override int Size => 30;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteInt(m_item.CompoundTemplate?.Id ?? 0);

            byte count = 0;
            if (m_item.CompoundManastoneCount > 0)
            {
                foreach (var stone in m_item.CompoundManastones)
                {
                    if (count == 6) break;
                    packet.WriteInt(stone?.Template.Id ?? 0);
                    count++;
                }
            }
            if (count < 6)
                packet.Skip((6 - count) * 4);

            packet.WriteShort(0);
        }
    }
    public class ArmorInfoBlobEntry : ItemBlobEntry
    {
        public ArmorInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.ArmorInfo, owner, item)
        {
        }

        public override int Size => 20;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteLong((long)m_item.Template.EquipmentSlots);
            packet.WriteLong(0);//TODO! secondary slot?
            packet.WriteBool(m_item.Template.CanDye);//Can Dye
            packet.WriteColor((ColorRGB)m_item.Color);
        }
    }
    public class WeaponInfoBlobEntry : ItemBlobEntry
    {
        public WeaponInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.WeaponInfo, owner, item)
        {
        }

        public override int Size => 16;

        public override void WriteData(ServerPacket packet)
        {
            if (m_item.Template.IsTwoHandWeapon)
            {
                packet.WriteLong((long)EquipmentSlot.MainHand | (long)EquipmentSlot.SubHand);
                packet.WriteLong(0);
            }
            else
            {
                packet.WriteLong((long)EquipmentSlot.MainHand);
                packet.WriteLong((long)EquipmentSlot.SubHand);
            }
        }
    }
    public class AccessoryInfoBlobEntry : ItemBlobEntry
    {
        public AccessoryInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.AccessoryInfo, owner, item)
        {
        }

        public override int Size => 16;

        public override void WriteData(ServerPacket packet)
        {
            switch (m_item.Template.EquipmentSlots)
            {
                case EquipmentSlot.EitherEar:
                    packet.WriteLong((long)EquipmentSlot.EarLeft);
                    packet.WriteLong((long)EquipmentSlot.EarRight);
                    break;
                case EquipmentSlot.EitherFinger:
                    packet.WriteLong((long)EquipmentSlot.FingerLeft);
                    packet.WriteLong((long)EquipmentSlot.FingerRight);
                    break;
                case EquipmentSlot.EitherBattery:
                    packet.WriteLong((long)EquipmentSlot.BatteryLeft);
                    packet.WriteLong((long)EquipmentSlot.BatteryRight);
                    break;
                default:
                    packet.WriteLong((long)m_item.Template.EquipmentSlots);
                    packet.WriteLong(0);
                    break;
            }
        }
    }
    public class ShieldInfoBlobEntry : ItemBlobEntry
    {
        public ShieldInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.ShieldInfo, owner, item)
        {
        }

        public override int Size => 20;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteLong((long)m_item.Template.EquipmentSlots);
            packet.WriteLong(0);
            packet.WriteBool(m_item.Template.CanDye);//Can Dye
            packet.WriteColor((ColorRGB)m_item.Color);
        }
    }
    public class PlumeInfoBlobEntry : ItemBlobEntry
    {
        public PlumeInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.PlumeInfo, owner, item)
        {
        }

        public override int Size => 16;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteLong((long)m_item.Template.EquipmentSlots);
            packet.WriteLong((long)m_item.Template.EquipmentSlots);
        }
    }
    public class BraceletInfoBlobEntry : ItemBlobEntry
    {
        public BraceletInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.BraceletInfo, owner, item)
        {
        }

        public override int Size => 16;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteLong((long)m_item.Template.EquipmentSlots);
            packet.WriteLong((long)m_item.Template.EquipmentSlots);
        }
    } 
    public class BonusInfoBlobEntry : ItemBlobEntry
    {
        AStatFunction m_modifire;
        public BonusInfoBlobEntry(PlayerObject owner, ItemObject item, AStatFunction modifire) : base(ItemBlobType.BonusInfo, owner, item)
        {
            m_modifire = modifire;
        }

        public override int Size => 7;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteShort((short)m_modifire.StatName);
            packet.WriteInt(m_modifire.Value * m_modifire.StatName.GetSign());
            packet.WriteBool(m_modifire.IsPercent);
        }
    }
    public class IdentificationInfoBlobEntry : ItemBlobEntry
    {
        public IdentificationInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.IdentificationInfo, owner, item)
        {
        }

        public override int Size => 3;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteByte(0);//Bonus number
            packet.WriteByte(0);//Random count
            packet.WriteByte(0);
        }
    }
    public class PolishInfoBlobEntry : ItemBlobEntry
    {
        public PolishInfoBlobEntry(PlayerObject owner, ItemObject item) : base(ItemBlobType.PolishInfo, owner, item)
        {
        }

        public override int Size => 4;

        public override void WriteData(ServerPacket packet)
        {
            packet.WriteInt(m_item.Idianstone?.PolishCharge ?? 0);
        }
    }
}
