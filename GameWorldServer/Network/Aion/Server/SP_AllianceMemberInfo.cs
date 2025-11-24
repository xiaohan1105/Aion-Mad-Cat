using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Teams.Alliance;
using GameWorldServer.Model.AionObject.Teams.Alliance.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AllianceMemberInfo : ServerPacket
    {
        #region Variables
        PlayerAlliance m_party;
        PlayerObject m_eventPlayer;
        PlayerAllianceEvent m_event;
        #endregion
        public SP_AllianceMemberInfo(PlayerAlliance party, PlayerObject eventPlayer, PlayerAllianceEvent @event)
        {
            m_party = party;
            m_eventPlayer = eventPlayer;
            m_event = @event;
        }

        public override void WritePacket()
        {
            WriteUInt(m_party.TeamId);
            WriteUInt(m_eventPlayer.ObjectId);
            if (m_eventPlayer.Online)
            {
                WriteInt(m_eventPlayer.PlayerStats.MaxHealthPoint.Value);
                WriteInt(m_eventPlayer.PlayerStats.HealthPoint);
                WriteInt(m_eventPlayer.PlayerStats.MaxManaPoint.Value);
                WriteInt(m_eventPlayer.PlayerStats.ManaPoint);
                WriteInt(m_eventPlayer.PlayerStats.MaxFlyPoint.Value);
                WriteInt(m_eventPlayer.PlayerStats.FlyPoint);
            }
            else
            {
                WriteLong(0);
                WriteLong(0);
                WriteLong(0);
            }

            WriteInt(0);

            WriteInt(m_eventPlayer.WorldPosition.WorldId);
            WriteInt(m_eventPlayer.WorldPosition.WorldId);

            WritePosition(m_eventPlayer.WorldPosition.Position);
            WriteByte((byte)m_eventPlayer.PlayerClass);
            WriteByte((byte)m_eventPlayer.Gender);
            WriteByte(m_eventPlayer.Level);

            WriteByte((byte)m_event);

            WriteInt(0);

            switch (m_event)
            {
                case PlayerAllianceEvent.Leave:
                case PlayerAllianceEvent.Movement:
                case PlayerAllianceEvent.Disconnected:
                    break;
                case PlayerAllianceEvent.MemberPartyChange:
                    WriteString(m_eventPlayer.Name);
                    break;
                default:
                    WriteString(m_eventPlayer.Name);
                    WriteLong(0);
                    WriteByte((byte)(m_eventPlayer.Online ? 0x7F : 0));
                    var abnormals = m_eventPlayer.EffectController.AbnormalEffects;
                    WriteShort(abnormals.Count);
                    foreach (var abnormal in abnormals)
                    {
                        WriteUInt(abnormal.Effector.ObjectId);
                        WriteUShort(abnormal.SkillId);
                        WriteByte((byte)abnormal.SkillLevel);
                        WriteByte((byte)abnormal.SkillTemplate.TargetSlot);
                        WriteInt(abnormal.RemainTime);
                        WriteShort(0);
                    }
                    WriteBytes(new byte[32]);
                    break;
            }
        }
    }
}
