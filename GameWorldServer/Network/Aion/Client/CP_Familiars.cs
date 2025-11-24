using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Familiars : ClientPacket
    {
        #region Variables
        short m_action;
        int m_subAction;
        int m_panelAction;
        uint m_itemObjectId;
        uint m_familiarObjectId;
        string m_name;
        bool m_locked;
        uint[] m_materialFamiliarObjetIds;
        int m_dopingItemId;
        int m_targetSlot;
        int m_destinationSlot;
        bool m_skillCharge, m_autoSkillCharge;
        bool m_autoFunction;
        #endregion
        public override void ReadProcessPacket()
        {
            m_action = ReadShort();
            switch (m_action)
            {
                case 0:
                    m_itemObjectId = ReadUInt();
                    break;
                case 1:
                    m_familiarObjectId = ReadUInt();
                    break;
                case 2:
                    m_familiarObjectId = ReadUInt();
                    m_name = ReadString();
                    break;
                case 3:
                    m_familiarObjectId = ReadUInt();
                    m_locked = ReadBool();
                    break;
                case 4:
                case 5:
                case 7:
                    m_familiarObjectId = ReadUInt();
                    break;
                case 6:
                    m_materialFamiliarObjetIds = new uint[10];
                    m_familiarObjectId = ReadUInt();
                    for (int i = 0; i < 10; i++)
                    {
                        m_materialFamiliarObjetIds[i] = ReadUInt();
                    }
                    break;
                case 8:
                    m_materialFamiliarObjetIds = new uint[4];
                    for (int i = 0; i < 4; i++)
                    {
                        m_materialFamiliarObjetIds[i] = ReadUInt();
                    }
                    break;
                case 9:
                    m_panelAction = ReadInt();
                    switch (m_panelAction)
                    {
                        case 0:
                            m_subAction = ReadInt();
                            m_familiarObjectId = ReadUInt();
                            switch (m_subAction)
                            {
                                case 0://Add item
                                case 3://Buff on
                                    m_dopingItemId = ReadInt();
                                    m_targetSlot = ReadInt();
                                    break;
                                case 1://Remove item
                                case 2://Move item
                                    m_targetSlot = ReadInt();
                                    m_destinationSlot = ReadInt();
                                    break;
                                case 4://Unk
                                    break;
                            }
                            break;
                        case 1://Auto Loot
                            m_familiarObjectId = ReadUInt();
                            break;
                    }
                    break;
                case 11:
                    m_skillCharge = ReadBool();
                    m_autoSkillCharge = ReadBool();
                    break;
                case 12:
                    m_autoFunction = ReadBool();
                    break;
                case 14://Update doping items
                    m_targetSlot = ReadByte();
                    var unk2 = ReadShort();
                    break;
                default:
                    break;
            }
        }

        public override void RunProcessPacket()
        {
            Log.Debug($"Familiar Action:{m_action} PanelAction:{m_panelAction} SubAction:{m_subAction}");
            var player = Connection.AionConnection().Player;
            switch (m_action)
            {
                case 0:
                    player.PlayerController.UseFamiliarScroll(m_itemObjectId);
                    break;
                case 1:
                    FamiliarService.RemoveFamiliar(player, m_familiarObjectId, true);
                    break;
                case 2:
                    FamiliarService.RenameFamiliar(player, m_familiarObjectId, m_name);
                    break;
                case 3:
                    FamiliarService.LockFamiliar(player, m_familiarObjectId, m_locked);
                    break;
                case 4:
                    FamiliarService.SummonFamiliar(player, m_familiarObjectId);
                    break;
                case 5:
                    FamiliarService.DismissFamiliar(player);
                    break;
                case 6:
                    FamiliarService.GrowthUpFamiliar(player, m_familiarObjectId, m_materialFamiliarObjetIds);
                    break;
                case 7:
                    FamiliarService.EvolutionUpFamiliar(player, m_familiarObjectId);
                    break;
                case 8:
                    FamiliarService.ComposeFamiliar(player, m_materialFamiliarObjetIds);
                    break;
                case 9:
                    switch (m_panelAction)
                    {
                        case 0:
                            switch (m_subAction)
                            {
                                case 0://Add item
                                    FamiliarService.AddDopingItem(player, m_familiarObjectId, m_dopingItemId, m_targetSlot);
                                    break;
                                case 1://Remove item
                                    FamiliarService.RemoveDopingItem(player, m_familiarObjectId, m_targetSlot);
                                    break;
                                case 2://Move item
                                    FamiliarService.MoveDopingItem(player, m_familiarObjectId, m_targetSlot, m_destinationSlot);
                                    break;
                                case 3://Buff on
                                    FamiliarService.UseDopingItem(player, m_familiarObjectId, m_dopingItemId, m_targetSlot);
                                    break;
                                case 4://Unk
                                    break;
                            }
                            break;
                        case 1://Auto Loot
                            FamiliarService.TriggerFamiliarLoot(player, m_familiarObjectId);
                            break;
                    }
                    break;
                case 10:
                    FamiliarService.FunctionApply(player);
                    break;
                case 11:
                    FamiliarService.ChargingSkillPoints(player, m_skillCharge, m_autoSkillCharge);
                    break;
                case 12:
                    player.FamiliarFunction.AutoFunction = m_autoFunction;
                    break;
                case 13:
                    FamiliarService.FunctionUnapply(player);
                    break;
                case 14:
                    FamiliarService.UpdateUseDopingItem(player, m_targetSlot);
                    break;
                default:
                    break;
            }
        }
    }
}
