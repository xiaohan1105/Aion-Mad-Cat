using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Familiars : ServerPacket
    {
        #region Variables
        short m_action;
        byte m_panelAction;
        byte m_subAction;

        NewFamiliarType m_newType;
        bool m_isMaterial;

        FamiliarObject m_familiar;

        bool m_partTable;
        IEnumerable<FamiliarObject> m_familiars;

        int m_itemId;
        int m_itemSlot1, m_itemSlot2;

        uint m_npcObjectId;
        #endregion
        public static SP_Familiars CreateFamiliarTable(IEnumerable<FamiliarObject> familiars, bool partTable = false) => new SP_Familiars() { m_action = 0, m_familiars = familiars, m_partTable = partTable }; 
        public static SP_Familiars CreateNewFamiliar(FamiliarObject familiar, NewFamiliarType newFamiliarType) => new SP_Familiars() { m_action = 1, m_familiar = familiar, m_newType = newFamiliarType }; 
        public static SP_Familiars CreateRemoveFamiliar(FamiliarObject familiar, bool isMaterial) => new SP_Familiars() { m_action = 2, m_familiar = familiar, m_isMaterial = isMaterial }; 
        public static SP_Familiars CreateRenameFamiliar(FamiliarObject familiar) => new SP_Familiars() { m_action = 3, m_familiar = familiar }; 
        public static SP_Familiars CreateLockFamiliar(FamiliarObject familiar) => new SP_Familiars() { m_action = 4, m_familiar = familiar }; 
        public static SP_Familiars CreateSpawnFamiliar(FamiliarObject familiar) => new SP_Familiars() { m_action = 5, m_familiar = familiar }; 
        public static SP_Familiars CreateDespawnFamiliar(FamiliarObject familiar) => new SP_Familiars() { m_action = 6, m_familiar = familiar }; 
        public static SP_Familiars CreateUpdateFamiliarGrowth(FamiliarObject familiar) => new SP_Familiars() { m_action = 7, m_familiar = familiar }; 
        public static SP_Familiars CreateUpdateFamiliarTemplate(FamiliarObject familiar) => new SP_Familiars() { m_action = 1, m_familiar = familiar, m_newType = NewFamiliarType.LevelUp }; 
        public static SP_Familiars CreateDopingAddItem(FamiliarObject familiar, int itemId, int slot) => new SP_Familiars() { m_action = 8, m_panelAction = 0, m_subAction = 0, m_familiar = familiar, m_itemId = itemId, m_itemSlot1 = slot }; 
        public static SP_Familiars CreateDopingRemoveItem(FamiliarObject familiar, int slot) => new SP_Familiars() { m_action = 8, m_panelAction = 0, m_subAction = 1, m_familiar = familiar, m_itemSlot1 = slot }; 
        public static SP_Familiars CreateDopingMoveItem(FamiliarObject familiar, int slot1, int slot2) => new SP_Familiars() { m_action = 8, m_panelAction = 0, m_subAction = 2, m_familiar = familiar, m_itemSlot1 = slot1, m_itemSlot2 = slot2 }; 
        public static SP_Familiars CreateDopingUseItem(FamiliarObject familiar, int itemId, int slot) => new SP_Familiars() { m_action = 8, m_panelAction = 0, m_subAction = 3, m_familiar = familiar, m_itemId = itemId, m_itemSlot1 = slot }; 
        public static SP_Familiars CreateLooting(FamiliarObject familiar) => new SP_Familiars() { m_action = 8, m_panelAction = 1, m_subAction = 0, m_familiar = familiar };
        public static SP_Familiars CreateLootingNpc(uint npcObjectId, bool showMsg = false) => new SP_Familiars() { m_action = 8, m_panelAction = 1, m_subAction = (byte)(showMsg ? 1 : 2), m_npcObjectId = npcObjectId };
        public static SP_Familiars CreateFunctionTime() => new SP_Familiars() { m_action = 9 }; 
        public static SP_Familiars CreateSkillPointUpdate() => new SP_Familiars() { m_action = 11 }; 
        public static SP_Familiars CreateAutoFunctionUpdate() => new SP_Familiars() { m_action = 12 };
        public static SP_Familiars CreateUpdateDopingUseItem(FamiliarObject familiar, int slot) => new SP_Familiars() { m_action = 13, m_familiar = familiar, m_itemSlot1 = slot };
        public override void WritePacket()
        {
            var player = Connection.AionConnection().Player;
            WriteShort(m_action);
            switch (m_action)
            {
                case 0://Familiar list
                    WriteBool(m_partTable);//first table false, others true: table limit 133 count
                    WriteShort(m_familiars.Count());//Size
                    foreach (var familiar in m_familiars)
                    {
                        WriteUInt(familiar.ObjectId);
                        WriteInt(familiar.ModelId);
                        WriteInt(0);
                        WriteUInt(familiar.Master.ObjectId);
                        WriteInt(familiar.ModelId);
                        WriteString(familiar.Name);
                        WriteLong(familiar.Birthday.ToUnixSec());
                        WriteInt(familiar.Growth);
                        WriteBool(familiar.Locked);

                        WriteInt(familiar.FoodItem);
                        WriteInt(familiar.DrinkItem);

                        WriteInt(familiar.Scroll1);
                        WriteInt(familiar.Scroll2);
                        WriteInt(familiar.Scroll3);
                        WriteInt(familiar.Scroll4);

                        WriteBool(false);
                    }
                    break;
                case 1://New familiar
                    WriteInt((int)m_newType);//type 0 item, 1 levelup, 2 success combination, 3 unsuccess combination
                    WriteInt(0);
                    WriteShort(0);
                    WriteUInt(m_familiar.ObjectId);
                    WriteInt(m_familiar.ModelId);
                    WriteInt(0);
                    WriteUInt(m_familiar.Master.ObjectId);
                    WriteInt(m_familiar.ModelId);
                    WriteString(m_familiar.Name);
                    WriteLong(m_familiar.Birthday.ToUnixSec());
                    WriteInt(m_familiar.Growth);
                    WriteBool(m_familiar.Locked);

                    WriteInt(m_familiar.FoodItem);
                    WriteInt(m_familiar.DrinkItem);

                    WriteInt(m_familiar.Scroll1);
                    WriteInt(m_familiar.Scroll2);
                    WriteInt(m_familiar.Scroll3);
                    WriteInt(m_familiar.Scroll4);

                    WriteBool(false);
                    break;
                case 2://Remove
                    WriteBool(false);
                    WriteBool(m_isMaterial);
                    WriteUInt(m_familiar.ObjectId);
                    break;
                case 3://Rename
                    WriteUInt(m_familiar.ObjectId);
                    WriteString(m_familiar.Name);
                    break;
                case 4://Lock
                    WriteUInt(m_familiar.ObjectId);
                    WriteBool(m_familiar.Locked);
                    break;
                case 5://Spawn
                    WriteString(m_familiar.Name);
                    WriteUInt(m_familiar.ObjectId);
                    WriteInt(m_familiar.ModelId);
                    WriteUInt(m_familiar.Master.ObjectId);
                    break;
                case 6://Despawn
                    WriteUInt(m_familiar.ObjectId);
                    WriteByte(1);
                    break;
                case 7://GrowthUp
                    WriteUInt(m_familiar.ObjectId);
                    WriteInt(m_familiar.Growth);
                    break;
                case 8://Panels
                    WriteByte(m_panelAction);
                    WriteByte(m_subAction);
                    switch (m_panelAction)
                    {
                        case 0:
                            switch (m_subAction)
                            {
                                case 0:
                                case 3:
                                    WriteUInt(m_familiar.ObjectId);
                                    WriteInt(m_itemId);
                                    WriteInt(m_itemSlot1);
                                    break;
                                case 1:
                                    WriteUInt(m_familiar.ObjectId);
                                    WriteInt(m_itemSlot1);
                                    break;
                                case 2:
                                    WriteUInt(m_familiar.ObjectId);
                                    WriteInt(m_itemSlot1);
                                    WriteInt(m_itemSlot2);
                                    break;
                            }
                            break;
                        case 1:
                            switch (m_subAction)
                            {
                                case 0:
                                    WriteBool(m_familiar.FamiliarController.Looting);
                                    break;
                                default:
                                    WriteUInt(m_npcObjectId);
                                    break;
                            }
                            break;
                    }
                    break;
                case 9:
                    WriteLong(player.FamiliarFunction.ExpireTime != DateTime.MinValue ? player.FamiliarFunction.ExpireTime.ToUnixSec() : 0);//Sec
                    break;
                case 10:
                    WriteBool(player.FamiliarFunction.Active);
                    break;
                case 11:
                    WriteInt(player.FamiliarSkillPoint);
                    WriteShort(player.AutoFamiliarSkillCharge ? 1 : 0);
                    break;
                case 12:
                    WriteInt(player.FamiliarFunction.AutoFunction ? 1 : 0);
                    break;
                case 13:
                    WriteUInt(m_familiar.ObjectId);
                    WriteShort(m_itemSlot1);
                    WriteByte(0);
                    break;
                default:
                    break;
            }
        }
    }
}
