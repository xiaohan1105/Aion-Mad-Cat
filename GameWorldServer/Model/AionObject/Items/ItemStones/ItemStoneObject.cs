using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items.ItemStones.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Functions;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Items.ItemStones
{
    public class ItemStoneObject : IStatOwner
    {
        #region Variables
        protected DBItemStone m_dBItemStone;
        protected ItemObject m_owner;
        protected ItemTemplate m_template;
        protected List<AStatFunction> m_functions;
        #endregion
        #region Properties
        public DBItemStone DBItemStone => m_dBItemStone;
        public ItemObject OwnerItem => m_owner;
        public ItemTemplate Template => m_template;
        public ItemStoneType StoneType => m_dBItemStone.ItemStoneType;
        public byte Slot => m_dBItemStone.Slot;
        public IEnumerable<AStatFunction> Functions => m_functions;
        #endregion
        public ItemStoneObject(DBItemStone dBItemStone)
        {
            m_dBItemStone = dBItemStone;
            m_template = DataManager.Instance.ItemTemplates[dBItemStone.TemplateId];
            CalcFunctions();
        }
        public ItemStoneObject(ItemObject owner, ItemTemplate template, ItemStoneType type, byte slot = 0)
        {
            m_owner = owner;
            m_template = template;
            m_dBItemStone = new DBItemStone(owner.ObjectId, template.Id, type, slot);
            CalcFunctions();
        }
        public void SetOwner(ItemObject owner)
        {
            m_owner = owner;
            m_dBItemStone.OwnerItemObjectId = owner.ObjectId;
        }
        protected virtual void CalcFunctions()
        {
            m_functions = new List<AStatFunction>();
        }
    }
}
