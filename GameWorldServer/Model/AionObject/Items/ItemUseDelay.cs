using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System;

namespace GameWorldServer.Model.AionObject.Items
{
    public class ItemUseDelay
    {
        #region Variables
        protected PlayerObject m_player;
        protected ItemTemplate m_template;
        protected DateTime m_endTime;
        #endregion
        #region Properties
        public short DelayId => m_template.UseDelayTypeId;
        public int DelayTime => m_template.UseDelay;
        public DateTime Cooltime { get => m_endTime; set => m_endTime = value; }
        public uint ObjectId => m_player.ObjectId;
        #endregion
        public ItemUseDelay(PlayerObject player, ItemTemplate itemTemplate, DateTime endTime)
        {
            m_player = player;
            m_template = itemTemplate;
            m_endTime = endTime;
        }
    }
}
