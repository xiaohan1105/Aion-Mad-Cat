using Common.Network.Packets.Aion;
using System.Collections.Generic;
using System.Linq;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_UpdatePlayerAppearance : ServerPacket
    {
        PlayerObject m_player;

        public SP_UpdatePlayerAppearance(PlayerObject player)
        {
            m_player = player;
        }

        public override void WritePacket()
        {
            WriteUInt(m_player.ObjectId);
            EquipmentSlot mask = 0;
            List<ItemObject> Equipment = m_player.Equipment.AppearanceItems.ToList();
            foreach (ItemObject item in Equipment)
            {
                switch (item.EquipSlot)
                {
                    case EquipmentSlot.EitherHand:
                        mask |= EquipmentSlot.MainHand;
                        break;
                    case EquipmentSlot.EitherEar:
                        mask |= EquipmentSlot.EarLeft;
                        break;
                    case EquipmentSlot.EitherFinger:
                        mask |= EquipmentSlot.FingerLeft;
                        break;
                    case EquipmentSlot.EitherBattery:
                        mask |= EquipmentSlot.BatteryLeft;
                        break;
                    default:
                        mask |= item.EquipSlot;
                        break;
                }
            }

            WriteUInt((uint)mask);

            foreach (ItemObject item in Equipment)
            {
                WriteInt(item.ModelId);
                WriteInt(item.Godstone?.TemplateId ?? 0);
                WriteColor(item.Color);
                WriteInt(item.EffectMask);
            }
        }
    }
}
