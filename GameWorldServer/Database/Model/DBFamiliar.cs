using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Factories;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("familiars")]
    public class DBFamiliar : DbData
    {
        #region Variables
        protected uint m_objectId;
        protected uint m_playerId;
        protected int m_templateId;
        protected string m_name;
        protected DateTime m_birthday;
        protected int m_growth;
        protected bool m_locked;
        protected string m_dopingBag = "0,0,0,0,0,0";
        #endregion
        #region Column properties
        [DbPrimaryKey]
        [DbIdLock(GameIdStorageType.Players)]
        [DbColumn("object_id")]
        public uint ObjectId { get => m_objectId; set { m_objectId = value; } }
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("template_id")]
        public int TemplateId { get => m_templateId; set { m_templateId = value; OnPropertyChanged(); } }
        [DbColumn("name")]
        [DbDefaultValue("''")]
        public string Name { get => m_name; set { m_name = value; OnPropertyChanged(); } }
        [DbColumn("birthday")]
        public DateTime Birthday { get => m_birthday; set { m_birthday = value; OnPropertyChanged(); } }
        [DbColumn("growth")]
        public int Growth { get => m_growth; set { m_growth = value; OnPropertyChanged(); } }
        [DbColumn("locked")]
        public bool Locked { get => m_locked; set { m_locked = value; OnPropertyChanged(); } }
        [DbColumn("doping_bag")]
        public string DopingBag { get => m_dopingBag; set { m_dopingBag = value; OnPropertyChanged(); } }
        #endregion
        public DBFamiliar() : base()
        {

        }

        public DBFamiliar(uint objectId, uint playerId, int templateId)
        {
            m_objectId = objectId;
            m_playerId = playerId;
            m_templateId = templateId;
            m_name = string.Empty;
            m_birthday = DateTime.Now;
            m_locked = false;
        }
    }
}
