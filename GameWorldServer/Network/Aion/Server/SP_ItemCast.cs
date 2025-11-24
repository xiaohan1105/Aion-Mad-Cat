using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ItemCast : ServerPacket
    {
        uint m_playerId, m_targetId, m_itemId;
        int m_templateId, m_castingDelay;
        short m_castAnimationId;

        public SP_ItemCast(ItemUseEnv itemUseEnv) :this(itemUseEnv.Player.ObjectId, itemUseEnv.TargetItem?.ObjectId ?? 0, itemUseEnv.UsingItem.ObjectId, itemUseEnv.UsingItem.TemplateId, itemUseEnv.CastAnimationId == 0 ? itemUseEnv.CastingDelay : 0, itemUseEnv.CastAnimationId)
        {

        }

        public SP_ItemCast(uint playerId, uint targetId, uint itemId, int templateId, int castingDelay, short castAnimationId)
        {
            m_playerId = playerId;
            m_targetId = targetId;
            m_itemId = itemId;
            m_templateId = templateId;
            m_castingDelay = castingDelay;
            m_castAnimationId = castAnimationId;
        }

        public override void WritePacket()
        {
            WriteUInt(m_playerId);
            WriteUInt(m_targetId);
            WriteUInt(m_itemId);
            WriteInt(m_templateId);
            WriteInt(m_castingDelay);
            WriteShort(m_castAnimationId);
            WriteShort(1);
            WriteInt(0);
        }
    }
}
