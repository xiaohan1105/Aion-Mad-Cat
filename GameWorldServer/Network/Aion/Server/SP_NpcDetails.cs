using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_NpcDetails : ServerPacket
    {
        ACreatureObject m_npc;
        NpcTemplate m_template;
        ushort m_editorId;
        NpcObjectType m_npcObjectType;

        public SP_NpcDetails(NpcObject npc)
        {
            m_npc = npc;
            m_template = npc.NpcTemplate;
            m_editorId = npc.EditorId;
            m_npcObjectType = npc.NpcObjectType;
        }
        public SP_NpcDetails(SummonObject summon)
        {
            m_npc = summon;
            m_template = (NpcTemplate)summon.CreatureTemplate;
            m_editorId = 0;
            m_npcObjectType = summon.NpcObjectType;
        }
        public override void WritePacket()
        {
            var player = Connection.AionConnection().Player;
            WritePosition(m_npc.WorldPosition.Position);
            WriteUInt(m_npc.ObjectId);
            WriteInt(m_template.Id);
            WriteInt(m_npc.ModelId);

            WriteByte((byte)m_npc.TribeCharacterType(player)); // Attackable...
            WriteShort((short)m_npc.State); // NPC State
            WriteByte(m_npc.WorldPosition.Heading);
            WriteInt(m_npc.NameId);

            WriteInt(m_template.NpcTitleId); // NPC Title ID

            Skip(7);

            WriteInt((int)((m_npc is SummonObject summon) ? (summon.Master?.ObjectId ?? 0) : 0));//creator Id
            WriteString(m_template.Id.ToString());//Master name TODO

            WriteByte(m_npc.CreatureStats.HealthPercent); // % HP
            WriteInt(m_npc.CreatureStats.MaxHealthPoint.Value); // Max HP

            WriteByte(m_npc.Level); // NPC Level

            float weaponBonus = 0f;
            if(m_template.VisibleEquipments != null)
            {
                WriteInt((int)m_template.VisibleEquipments.EquipSlots);//Equip mask
                foreach (var item in m_template.VisibleEquipments.ItemIds)
                {
                    WriteInt(item);
                    WriteInt(0);
                    WriteInt(0);
                    WriteInt(0);
                }
                if(m_template.VisibleEquipments.EquipSlots.HasFlag(EquipmentSlot.EitherHand))
                {
                    weaponBonus = 0.1f;
                }
            }
            else
            {
                WriteInt(0);
            }
            WriteFloat(m_template.BoundRadius.Front + 0.125f + weaponBonus);


            WriteFloat(1f); // NPC Height
            WriteFloat(m_npc.MoveController.MovementSpeed); // NPC Speed

            if (m_template.Id == 210706)
            {

            }

            WriteShort(m_npc.CreatureStats.AttackDelay.Value);
            WriteShort(m_npc.CreatureStats.AttackDelay.Value);

            WriteByte(0);

            WritePosition(m_npc.MoveController.TargetDest);
            WriteByte((byte)m_npc.MoveController.MovementMask);

            WriteUShort(m_editorId); // Editor Id

            WriteLong(0);
            WriteByte((byte)m_npc.VisualState); // Visual State

            WriteShort((short)m_npcObjectType); // NPC Type
            WriteByte(0);
            WriteUInt(m_npc.TargetObjId);
            WriteInt(0);
            WriteInt(0);
        }
    }
}
