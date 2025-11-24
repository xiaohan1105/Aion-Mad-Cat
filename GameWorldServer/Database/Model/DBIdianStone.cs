using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("item_idians")]
    public class DBIdianStone : DbData
    {
        #region Variables
        protected uint m_ownerItemObjectId;
        protected int m_templateId;
        protected byte m_groupId;
        protected int m_value;
        #endregion
        #region Column properties
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBItem), "object_id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("owner_item_object_id")]
        public uint OwnerItemObjectId { get => m_ownerItemObjectId; set { m_ownerItemObjectId = value; OnPropertyChanged(); } }
        [DbColumn("template_id")]
        public int TemplateId { get => m_templateId; set { m_templateId = value; OnPropertyChanged(); } }
        [DbColumn("group_id")]
        public byte GroupId { get => m_groupId; set { m_groupId = value; OnPropertyChanged(); } }
        [DbColumn("value")]
        public int Value { get => m_value; set { m_value = value; OnPropertyChanged(); } }
        #endregion
        public DBIdianStone() : base()
        {

        }

        public DBIdianStone(uint ownerItemObjectId, int templateId, byte groupId, int value)
        {
            m_ownerItemObjectId = ownerItemObjectId;
            m_templateId = templateId;
            m_groupId = groupId;
            m_value = value;
        }
    }
}
