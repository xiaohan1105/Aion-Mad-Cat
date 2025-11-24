using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers.Move;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using MathCore;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_SummonMove : ClientPacket
    {
        Vector3F _pos, _pos2, _vehicle;
        byte _heading, _glideFlag;
        int _unk1, _unk2;
        MovementMask _type;
        uint m_summonObjectId;

        public override void ReadProcessPacket()
        {
            m_summonObjectId = ReadUInt();
            _pos = ReadCoordinates();
            _heading = ReadByte();
            _type = (MovementMask)ReadByte();

            if (_type.HasFlag(MovementMask.StartMove))
            {
                if (!_type.HasFlag(MovementMask.Mouse))
                {
                    _pos2 = _pos;
                }
                else
                {
                    _pos2 = ReadCoordinates();
                }
            }
            if (_type.HasFlag(MovementMask.Glide))
            {
                _glideFlag = ReadByte();
            }
            if (_type.HasFlag(MovementMask.Vehicle))
            {
                _unk1 = ReadInt();
                _unk2 = ReadInt();
                _vehicle = ReadCoordinates();
            }
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;

            if ((player.PlayerController.Summon?.ObjectId ?? 0) != m_summonObjectId)
            {
                Log.Warn($"Summon move without active summon on {player.Name}");
                return;
            }
            var summon = player.PlayerController.Summon;

            if (summon.CreatureStats.AlreadyDespawn) return;

            if (summon.EffectController.IsAbnormalState(AbnormalState.CannotMove)) return;

            SummonMoveController moveController = summon.SummonMoveController;
            moveController.MovementMask = _type;

            if (_type.HasFlag(MovementMask.Glide))
            {
                moveController.GlideFlag = _glideFlag;
            }

            if (_type == 0)
            {
                moveController.OnStopMove();
            }
            else if (_type.HasFlag(MovementMask.StartMove))
            {
                moveController.SetNewDirection(_pos2, _heading);
                moveController.OnDepatureMove();
            }
            else
            {
                moveController.OnMove();
            }

            if (_type.HasFlag(MovementMask.Vehicle))
            {
                moveController.Vehicle = _vehicle;
                moveController.Unk1 = _unk1;
                moveController.Unk2 = _unk2;
            }
            WorldService.Instance.UpdatePosition(summon, _pos, _heading);
            moveController.UpdateLastMove();

            if (_type.HasFlag(MovementMask.StartMove) || _type == 0)
            {
                summon.SendPacketNearbyObjects(new SP_Move(summon));
            }
        }
    }
}
