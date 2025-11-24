using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("item_godstones")]
    public class DBGodStone : DbData
    {
        #region Variables
        protected uint m_ownerItemObjectId;
        protected int m_templateId;
        #endregion
        #region Column properties
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBItem), "object_id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("owner_item_object_id")]
        public uint OwnerItemObjectId { get => m_ownerItemObjectId; set { m_ownerItemObjectId = value; OnPropertyChanged(); } }
        [DbColumn("template_id")]
        public int TemplateId { get => m_templateId; set { m_templateId = value; OnPropertyChanged(); } }
        #endregion
        public DBGodStone() : base()
        {

        }

        public DBGodStone(uint ownerItemObjectId, int templateId) : base()
        {
            m_ownerItemObjectId = ownerItemObjectId;
            m_templateId = templateId;
        }
    }
}
