using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Model.AionObject.Items.ItemStones.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("item_stones")]
    public class DBItemStone : DbData
    {
        #region Variables
        protected uint m_ownerItemObjectId;
        protected int m_templateId;
        protected ItemStoneType m_itemStoneType;
        protected byte m_slot;
        #endregion
        #region Column properties
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBItem), "object_id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("owner_item_object_id")]
        public uint OwnerItemObjectId { get => m_ownerItemObjectId; set { m_ownerItemObjectId = value; OnPropertyChanged(); } }
        [DbColumn("template_id")]
        public int TemplateId { get => m_templateId; set { m_templateId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("stone_type")]
        public ItemStoneType ItemStoneType { get => m_itemStoneType; set { m_itemStoneType = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("slot")]
        public byte Slot { get => m_slot; set { m_slot = value; OnPropertyChanged(); } }
        #endregion
        public DBItemStone() : base()
        {

        }

        public DBItemStone(uint ownerItemObjectId, int templateId, ItemStoneType stoneType, byte slot) : base()
        {
            m_ownerItemObjectId = ownerItemObjectId;
            m_templateId = templateId;
            m_itemStoneType = stoneType;
            m_slot = slot;
        }
    }
}
