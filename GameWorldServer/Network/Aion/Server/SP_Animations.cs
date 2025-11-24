using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Animations;
using GameWorldServer.Model.Animations.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Animations : ServerPacket
    {
        byte m_action;
        PlayerAnimation m_anim;
        AnimType m_type;
        PlayerObject m_player;

        public static SP_Animations CreateLogin() => new SP_Animations(1);
        public static SP_Animations CreateAddAnimation(PlayerAnimation anim) => new SP_Animations(2) { m_anim = anim };
        public static SP_Animations CreateSetActiveAnimation(PlayerAnimation anim, AnimType type) => new SP_Animations(5) { m_anim = anim, m_type = type };
        public static SP_Animations CreateRemoveAnimation(PlayerAnimation anim) => new SP_Animations(6) { m_anim = anim };
        public static SP_Animations CreateActiveAnimations(PlayerObject player) => new SP_Animations(7) { m_player = player };
        protected SP_Animations(byte action)
        {
            m_action = action;
        }

        public override void WritePacket()
        {
            WriteByte(m_action);
            switch (m_action)
            {
                case 1:
                    var anims = Connection.AionConnection().Player.Animations;
                    WriteShort(anims.Count);//Size
                    foreach (var anim in anims.Animations)
                    {
                        WriteShort(anim.Id);
                        WriteInt(anim.RemainingTime);
                        WriteBool(anim.Active);
                    }
                    break;
                case 2: // Add motion
                    WriteShort(m_anim.Id);
                    WriteInt(m_anim.RemainingTime);
                    break;
                case 5: // Set motion
                    WriteShort(m_anim?.Id ?? 0);
                    WriteByte((byte)m_type);
                    break;
                case 6: // remove
                    WriteShort(m_anim.Id);
                    break;
                case 7:// Player motions
                    WriteUInt(m_player.ObjectId);
                    foreach (var anim in m_player.Animations.ActiveAnimations)
                    {
                        WriteShort(anim?.Id ?? 0);
                    }
                    break;
            }
        }
    }
}
