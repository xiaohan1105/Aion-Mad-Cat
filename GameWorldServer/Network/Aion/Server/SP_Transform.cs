using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Transform : ServerPacket
    {
        ACreatureObject m_creature;

        public SP_Transform(ACreatureObject creature)
        {
            m_creature = creature;
        }

        public override void WritePacket()
        {
            var transformController = m_creature.CreatureController.TransformController;
            WriteUInt(m_creature.ObjectId);
            WriteInt(transformController.TransformModelId);
            WriteShort((short)m_creature.State);
            WriteFloat(0.25f);
            WriteFloat(2f);
            WriteBool(transformController.TransformType == TransformType.None);
            WriteByte((byte)transformController.TransformType);
            WriteUInt(transformController.ClothItemId);
            WriteUInt(0);
            WriteBool(transformController.NonMoveable);//is non moveable form
            WriteInt(transformController.PanelId);
            WriteUInt(transformController.WeaponItemId);
            WriteByte(0);//bool ?
            WriteUShort(transformController.SkillId);
        }
    }
}
