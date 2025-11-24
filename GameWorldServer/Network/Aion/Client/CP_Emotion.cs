using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Network.Aion.Server;
using MathCore;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Emotion : ClientPacket
    {
        EmotionType m_type;
        MotionType m_motionType;
        uint m_targetObjectId;
        Vector3F m_position;
        byte m_heading;
        public override void ReadProcessPacket()
        {
            m_type = (EmotionType)ReadByte();
            switch (m_type)
            {
                case EmotionType.Chair_Sit:
                case EmotionType.Chair_Up:
                    m_position = ReadCoordinates();
                    m_heading = ReadByte();
                    break;
                case EmotionType.StartFlyBoostSpeed:
                    m_motionType = (MotionType)ReadInt();
                    break;
                case EmotionType.SocialEmote:
                    m_motionType = (MotionType)ReadShort();
                    m_targetObjectId = ReadUInt();
                    break;
                case EmotionType.Hit:
                    m_motionType = (MotionType)ReadInt();
                    break;
                default:
                    break;
            }
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            switch (m_type)
            {
                case EmotionType.SelectTarget:
                case EmotionType.Jump:
                    return;
                case EmotionType.Sit:
                    if (player.IsInState(CreatureState.PrivateShop)) return;
                    player.SetState(CreatureState.Resting);
                    break;
                case EmotionType.Stand:
                    player.UnSetState(CreatureState.Resting);
                    break;
                case EmotionType.Chair_Sit:
                    if (!player.IsInState(CreatureState.Attack))
                        player.SetState(CreatureState.Sit_Chair);
                    break;
                case EmotionType.Chair_Up:
                    player.UnSetState(CreatureState.Sit_Chair);
                    break;
                case EmotionType.Airline_Stop:
                    player.PlayerMoveController.OnAirlineStop();
                    break;
                case EmotionType.Walk:
                    if (player.FlyState != PlayerFlyState.Regular) return;
                    player.SetState(CreatureState.Walking);
                    break;
                case EmotionType.Run:
                    player.UnSetState(CreatureState.Walking);
                    break;
                case EmotionType.Fly:
                    player.PlayerMoveController.StartFly();
                    break;
                case EmotionType.Land:
                    player.PlayerMoveController.EndFly(false, false);
                    break;
                case EmotionType.AttackMode:
                case EmotionType.AttackMode2:
                    player.SetState(CreatureState.Attack);
                    break;
                case EmotionType.RegularMode:
                case EmotionType.RegularMode2:
                    player.UnSetState(CreatureState.Attack);
                    break;
                case EmotionType.Powershard_Enable:
                    player.SetState(CreatureState.Powershard);
                    break;
                case EmotionType.Powershard_Disable:
                    player.UnSetState(CreatureState.Powershard);
                    break;
                case EmotionType.StartSprint:
                    player.PlayerController.StartSprint();
                    break;
                case EmotionType.EndSprint:
                    player.PlayerController.EndSprint();
                    break;
                case EmotionType.StartFlyBoostSpeed:
                    player.PlayerMoveController.StartBoostFly(m_motionType);
                    break;
                case EmotionType.StopFlyBoostSpeed:
                    player.PlayerMoveController.StopBoostFly();
                    break;
                default:
                    Log.Warn($"Unknow emotion type: {m_type}");
                    break;
            }
            player.SendPacketNearbyObjects(new SP_Emotion(player, m_type, m_motionType, m_targetObjectId, m_position, m_heading), true);
        }
    }
}
