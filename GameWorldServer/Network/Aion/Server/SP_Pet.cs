using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Enums;
using GameWorldServer.Network.Aion.Client;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Pet : ServerPacket
    {
        #region Variables
        protected PetAcion m_action;
        protected PetObject m_pet;
        protected IEnumerable<PetObject> m_pets;

        protected PetSubAction m_subAction;
        protected PetDopingAction m_dopingAction;
        protected int m_dopingItemId;
        protected int m_dopingSlot1, m_dopingSlot2;
        protected uint m_droppedNpcId;
        protected bool m_lootMsg;

        #endregion
        protected SP_Pet(PetAcion action)
        {
            m_action = action;
        }
        protected SP_Pet(PetAcion action, PetObject pet)
        {
            m_action = action;
            m_pet = pet;
        }
        protected SP_Pet(PetAcion action, IEnumerable<PetObject> pets)
        {
            m_action = action;
            m_pets = pets;
        }

        protected SP_Pet(PetAcion action, PetSubAction subAction, PetDopingAction dopingAction, int itemId, int dopingSlot1 = 0, int dopingSlot2 = 0)
        {
            m_action = action;
            m_subAction = subAction;
            m_dopingAction = dopingAction;
            m_dopingItemId = itemId;
            m_dopingSlot1 = dopingSlot1;
            m_dopingSlot2 = dopingSlot2;
        }
        protected SP_Pet(PetAcion action, PetSubAction subAction, PetDopingAction dopingAction, bool activated)
        {
            m_action = action;
            m_subAction = subAction;
            m_dopingAction = dopingAction;
        }
        protected SP_Pet(PetObject pet, PetAcion action, PetSubAction subAction, uint doppedNpcId, bool showMsg)
        {
            m_pet = pet;
            m_action = action;
            m_subAction = subAction;
            m_droppedNpcId = doppedNpcId;
            m_lootMsg = showMsg;
        }

        public static SP_Pet CreateTalkWithMerchant() => new SP_Pet(PetAcion.TalkWithMerchant);
        public static SP_Pet CreateTalkWithMinder() => new SP_Pet(PetAcion.TalkWithMinder);
        public static SP_Pet CreateLogin(IEnumerable<PetObject> pets) => new SP_Pet(PetAcion.LoginPets, pets);
        public static SP_Pet CreateSpawn(PetObject pet) => new SP_Pet(PetAcion.Spawn, pet);
        public static SP_Pet CreateDismiss(PetObject pet) => new SP_Pet(PetAcion.Dismiss, pet);
        public static SP_Pet CreateAdopt(PetObject pet) => new SP_Pet(PetAcion.Adopt, pet);
        public static SP_Pet CreateSurrender(PetObject pet) => new SP_Pet(PetAcion.Surrender, pet);
        public static SP_Pet CreateRename(PetObject pet) => new SP_Pet(PetAcion.Rename, pet);
        public static SP_Pet CreateDopingAddItem(int itemId, int dopingSlot1) => new SP_Pet(PetAcion.Doping, PetSubAction.Doping, PetDopingAction.AddItem, itemId, dopingSlot1);
        public static SP_Pet CreateDopingRemoveItem(int dopingSlot1) => new SP_Pet(PetAcion.Doping, PetSubAction.Doping, PetDopingAction.RemoveItem, 0, dopingSlot1);
        public static SP_Pet CreateDopingUseItem(int itemId) => new SP_Pet(PetAcion.Doping, PetSubAction.Doping, PetDopingAction.UseItem, itemId);
        public static SP_Pet CreateLooting(PetObject pet, uint droppedNpcId, bool showMsg = false) => new SP_Pet(pet, PetAcion.Doping, PetSubAction.Looting, droppedNpcId, showMsg);

        public override void WritePacket()
        {
            WriteShort((short)m_action);//Action Id
            switch (m_action)
            {
                case PetAcion.LoginPets:
                    WriteBool(false);//not first
                    WriteShort(m_pets.Count());//Size
                    foreach (var pet in m_pets)
                    {
                        WriteString(pet.Name);
                        WriteInt(pet.ModelId);
                        WriteUInt(pet.ObjectId);
                        WriteUInt(pet.Master.ObjectId);
                        WriteLong(0);
                        WriteInt(pet.DBPet.Birthday.ToUnixSec());
                        WriteInt(pet.ExpireTime != DateTime.MinValue ? (int)(pet.ExpireTime - DateTime.Now).TotalSeconds : 0);
                        WriteShort((short)pet.PetTemplate.FuncType1);
                        switch (pet.PetTemplate.FuncType1)
                        {
                            case PetFunctionType.Warehouse:
                                break;
                            case PetFunctionType.Feeding:
                                WriteInt(pet.FeedProgress);//FeedProgress
                                WriteInt(0);//RefeedDelay
                                break;
                            case PetFunctionType.Doping:
                                WriteInt(pet.FoodItem);//Food
                                WriteInt(pet.DrinkItem);//Drink
                                //Scrolls
                                WriteInt(pet.Scroll1);
                                WriteInt(pet.Scroll2);
                                WriteInt(pet.Scroll3);
                                WriteInt(pet.Scroll4);
                                WriteInt(pet.Scroll5);
                                WriteInt(pet.Scroll6);
                                break;
                            case PetFunctionType.Looting:
                                WriteBool(false);
                                break;
                            default:
                                break;
                        }
                        WriteShort((short)pet.PetTemplate.FuncType2);
                        switch (pet.PetTemplate.FuncType2)
                        {
                            case PetFunctionType.Warehouse:
                                break;
                            case PetFunctionType.Feeding:
                                WriteInt(pet.FeedProgress);//FeedProgress
                                WriteInt(0);//RefeedDelay
                                break;
                            case PetFunctionType.Doping:
                                WriteInt(pet.FoodItem);//Food
                                WriteInt(pet.DrinkItem);//Drink
                                //Scrolls
                                WriteInt(pet.Scroll1);
                                WriteInt(pet.Scroll2);
                                WriteInt(pet.Scroll3);
                                WriteInt(pet.Scroll4);
                                WriteInt(pet.Scroll5);
                                WriteInt(pet.Scroll6);
                                break;
                            case PetFunctionType.Looting:
                                WriteBool(false);
                                break;
                            default:
                                break;
                        }

                        WriteShort(1);//Appearance
                        WriteColor(pet.Color);
                        WriteInt(pet.DBPet.Decoration);

                        WriteLong(0);
                    }
                    break;
                case PetAcion.Adopt:
                    WriteString(m_pet.Name);
                    WriteInt(m_pet.ModelId);
                    WriteUInt(m_pet.ObjectId);
                    WriteUInt(m_pet.Master.ObjectId);
                    WriteLong(0);
                    WriteInt(m_pet.DBPet.Birthday.ToUnixSec());
                    WriteInt(m_pet.ExpireTime != DateTime.MinValue ? (int)(m_pet.ExpireTime - DateTime.Now).TotalSeconds : 0);
                    WriteShort((short)m_pet.PetTemplate.FuncType1);
                    switch (m_pet.PetTemplate.FuncType1)
                    {
                        case PetFunctionType.Warehouse:
                            break;
                        case PetFunctionType.Feeding:
                            WriteInt(m_pet.FeedProgress);//FeedProgress
                            WriteInt(0);//RefeedDelay
                            break;
                        case PetFunctionType.Doping:
                            WriteInt(m_pet.FoodItem);//Food
                            WriteInt(m_pet.DrinkItem);//Drink
                            //Scrolls
                            WriteInt(m_pet.Scroll1);
                            WriteInt(m_pet.Scroll2);
                            WriteInt(m_pet.Scroll3);
                            WriteInt(m_pet.Scroll4);
                            WriteInt(m_pet.Scroll5);
                            WriteInt(m_pet.Scroll6);
                            break;
                        case PetFunctionType.Looting:
                            WriteBool(false);
                            break;
                        default:
                            break;
                    }
                    WriteShort((short)m_pet.PetTemplate.FuncType2);
                    switch (m_pet.PetTemplate.FuncType2)
                    {
                        case PetFunctionType.Warehouse:
                            break;
                        case PetFunctionType.Feeding:
                            WriteInt(m_pet.FeedProgress);//FeedProgress
                            WriteInt(0);//RefeedDelay
                            break;
                        case PetFunctionType.Doping:
                            WriteInt(m_pet.FoodItem);//Food
                            WriteInt(m_pet.DrinkItem);//Drink
                            //Scrolls
                            WriteInt(m_pet.Scroll1);
                            WriteInt(m_pet.Scroll2);
                            WriteInt(m_pet.Scroll3);
                            WriteInt(m_pet.Scroll4);
                            WriteInt(m_pet.Scroll5);
                            WriteInt(m_pet.Scroll6);
                            break;
                        case PetFunctionType.Looting:
                            WriteBool(false);
                            break;
                        default:
                            break;
                    }

                    WriteShort(1);//Appearance
                    WriteColor(m_pet.Color);
                    WriteInt(m_pet.DBPet.Decoration);

                    WriteLong(0);
                    break;
                case PetAcion.Surrender:
                    WriteInt(m_pet.ModelId);
                    WriteUInt(m_pet.ObjectId);
                    WriteLong(0);
                    break;
                case PetAcion.Spawn:
                    WriteString(m_pet.Name);
                    WriteInt(m_pet.ModelId);
                    WriteUInt(m_pet.ObjectId);

                    WritePosition(m_pet.WorldPosition.Position);
                    WritePosition(m_pet.Controller.MoveController.TargetDest);
                    WriteByte(m_pet.WorldPosition.Heading);

                    WriteUInt(m_pet.Master.ObjectId);

                    WriteShort(1);//Appearance
                    WriteColor(m_pet.Color);
                    WriteInt(m_pet.DBPet.Decoration);
                    WriteLong(0);
                    break;
                case PetAcion.Dismiss:
                    WriteUInt(m_pet.ObjectId);
                    WriteBool(true);
                    break;
                case PetAcion.Food:

                    break;
                case PetAcion.Rename:
                    WriteUInt(m_pet.ObjectId);
                    WriteString(m_pet.Name);
                    break;
                case PetAcion.Mood:
                    break;
                case PetAcion.Doping:
                    WriteByte((byte)m_subAction);
                    switch (m_subAction)
                    {
                        case PetSubAction.Doping:
                            WriteByte((byte)m_dopingAction);
                            switch (m_dopingAction)
                            {
                                case PetDopingAction.AddItem:
                                    WriteInt(m_dopingItemId);
                                    WriteInt(m_dopingSlot1);
                                    break;
                                case PetDopingAction.RemoveItem:
                                    WriteInt(m_dopingSlot1);//unk
                                    break;
                                case PetDopingAction.MoveItem:
                                    break;//TODO scan
                                case PetDopingAction.UseItem:
                                    WriteInt(m_dopingItemId);
                                    break;
                            }
                            break;
                        case PetSubAction.Looting:
                            if (m_droppedNpcId != 0)// looting NPC
                            {// 0x02 display looted msg.
                                WriteByte((byte)(m_lootMsg ? 1 : 2));
                                WriteUInt(m_droppedNpcId);
                            }
                            else //loot function activation
                            {
                                WriteBool(false);
                                WriteBool(m_pet.PetController.Looting);
                            }
                            break;
                        case PetSubAction.AutoSell:
                            WriteBool(false);
                            WriteBool(m_pet.PetController.AutoSell);
                            break;
                        case PetSubAction.Buff:
                            WriteBool(m_pet.PetController.Buffing);
                            break;
                        default:
                            break;
                    }
                    break;
                default:
                    break;
            }
        }
    }
    public enum PetAcion
    {
        LoginPets = 0, 
        Adopt = 1,
        Surrender = 2,
        Spawn = 3,
        Dismiss = 4,
        TalkWithMerchant = 6,
        TalkWithMinder = 7,
        Food = 9,
        Rename = 10,
        Mood = 12,
        Doping = 13
    }
}
