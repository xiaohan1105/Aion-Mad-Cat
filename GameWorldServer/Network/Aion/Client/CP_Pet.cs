using Common.Models.Colors;
using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Pet : ClientPacket
    {
        #region Variables
        PetAcion m_action;
        uint m_eggObjId;
        int m_petId;
        string m_petName;
        bool m_appearance;
        ColorRGB m_color;
        int m_decoration;
        PetSubAction m_subAction;
        #region Doping
        PetDopingAction m_dopingAction;
        int m_dopingItemId;
        int m_dopingSlot1, m_dopingSlot2;
        bool m_looting, m_autoSell, m_buffing;
        #endregion
        #endregion
        public override void ReadProcessPacket()
        {
            m_action = (PetAcion)ReadShort();
            switch (m_action)
            {
                case PetAcion.Adopt:
                    m_eggObjId = ReadUInt();
                    m_petId = ReadInt();
                    m_appearance = ReadBool();
                    ReadByte();
                    m_color.R = ReadByte();//R
                    m_color.G = ReadByte();//G
                    m_color.B = ReadByte();//B
                    m_decoration = ReadInt();
                    ReadLong();
                    m_petName = ReadString();
                    break;
                case PetAcion.Surrender:
                case PetAcion.Spawn:
                case PetAcion.Dismiss:
                    m_petId = ReadInt();
                    break;
                case PetAcion.Rename:
                    m_petId = ReadInt();
                    m_petName = ReadString();
                    break;
                case PetAcion.Food://TODO
                    m_subAction = (PetSubAction)ReadInt();
                    switch (m_subAction)
                    {
                        case PetSubAction.Doping:
                            m_dopingAction = (PetDopingAction)ReadInt();
                            switch (m_dopingAction)
                            {
                                case PetDopingAction.AddItem:
                                case PetDopingAction.UseItem:
                                    m_dopingItemId = ReadInt();
                                    m_dopingSlot1 = ReadInt();
                                    break;
                                case PetDopingAction.RemoveItem:
                                    m_dopingSlot1 = ReadInt();
                                    m_dopingItemId = ReadInt();
                                    break;
                                case PetDopingAction.MoveItem:
                                    m_dopingSlot1 = ReadInt();
                                    m_dopingSlot2 = ReadInt();
                                    break;
                            }
                            break;
                        case PetSubAction.Looting:
                            m_looting = ReadInt() == 1;
                            break;
                        case PetSubAction.AutoSell:
                            m_autoSell = ReadInt() == 1;
                            int unkMerchant = ReadInt();
                            int unkMerchant2 = ReadInt();
                            break;
                        case PetSubAction.Buff:
                            m_buffing = ReadInt() == 1;
                            int unkBuffing = ReadInt();
                            int unkBuffing2 = ReadInt();
                            break;
                        default:
                            break;
                    }
                    break;
                case PetAcion.Mood://TODO
                    break;
                default:
                    break;
            }
        }
        public override void RunProcessPacket()
        {
            switch (m_action)
            {
                case PetAcion.Adopt:
                    PetService.Addopt(Connection.AionConnection().Player, m_eggObjId, m_petName, m_decoration, m_appearance ? m_color : ColorRGB.Zero);
                    break;
                case PetAcion.Surrender:
                    PetService.SurrenderPet(Connection.AionConnection().Player, m_petId);
                    break;
                case PetAcion.Spawn:
                    PetService.SpawnPet(Connection.AionConnection().Player, m_petId);
                    break;
                case PetAcion.Dismiss:
                    PetService.DespawnPet(Connection.AionConnection().Player, m_petId);
                    break;
                case PetAcion.Food:
                    switch (m_subAction)
                    {
                        case PetSubAction.Doping:
                            switch (m_dopingAction)
                            {
                                case PetDopingAction.AddItem:
                                    PetService.AddDopingItem(Connection.AionConnection().Player, m_dopingItemId, m_dopingSlot1);
                                    break;
                                case PetDopingAction.RemoveItem:
                                    PetService.RemoveDopingItem(Connection.AionConnection().Player, m_dopingItemId, m_dopingSlot1);
                                    break;
                                case PetDopingAction.MoveItem:
                                    PetService.MoveDopingItem(Connection.AionConnection().Player, m_dopingSlot1, m_dopingSlot2);
                                    break;
                                case PetDopingAction.UseItem://TODO item use
                                    PetService.UseDopingItem(Connection.AionConnection().Player, m_dopingItemId, m_dopingSlot1);
                                    break;
                            }
                            break;
                        case PetSubAction.Looting:
                            PetService.LootingPet(Connection.AionConnection().Player, m_looting);
                            break;
                        case PetSubAction.AutoSell://TODO Auto sell
                            break;
                        case PetSubAction.Buff://TODO Pet buff
                            break;
                        default:
                            break;
                    }
                    break;
                case PetAcion.Rename:
                    PetService.RenamePet(Connection.AionConnection().Player, m_petId, m_petName);
                    break;
                case PetAcion.Mood:
                    break;
                default:
                    break;
            }
        }
    }
    public enum PetSubAction
    {
        Doping = 2,
        Looting = 3,
        AutoSell = 4,
        Buff = 5
    }
    public enum PetDopingAction
    {
        AddItem = 0,
        RemoveItem = 1,
        MoveItem = 2,
        UseItem = 3
    }
}
