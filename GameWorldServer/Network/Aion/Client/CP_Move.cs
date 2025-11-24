using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Controllers.Move;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using MathCore;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Move : ClientPacket
    {
        Vector3F _pos, _pos2, _vehicle, _vector;
        byte _heading, _glideFlag;
        int _unk1, _unk2;
        MovementMask _type;

        public override void ReadProcessPacket()
        {
            _pos = ReadCoordinates();
            _heading = ReadByte();
            _type = (MovementMask)ReadByte();

            if(_type.HasFlag(MovementMask.StartMove))
            {
                if(!_type.HasFlag(MovementMask.Mouse))
                {
                    _vector = ReadCoordinates();
                    _pos2 = _pos + _vector;
                }
                else
                {
                    _pos2 = ReadCoordinates();
                }
            }
            if(_type.HasFlag(MovementMask.Glide))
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

            if (player.CreatureStats.AlreadyDespawn) return;

            if (player.EffectController.IsAbnormalState(AbnormalState.CannotMove)) return;
            
            PlayerMoveController moveController = player.PlayerMoveController;
            moveController.MovementMask = _type;

            //Log.Chat($"{_pos}");

            if (_type.HasFlag(MovementMask.Glide))
            {
                moveController.GlideFlag = _glideFlag;
                moveController.SwitchToGliding();
            }
            else
            {
                moveController.StopGliding();
            }

            if(_type == 0)
            {
                moveController.OnStopMove();
                moveController.StopGliding();
            }
            else if (_type.HasFlag(MovementMask.StartMove))
            {
                if (!_type.HasFlag(MovementMask.Mouse))
                {
                    moveController.Vector = _vector;
                }
                moveController.SetNewDirection(_pos2, _heading);
                moveController.OnDepatureMove();
            } 
            else
            {
                moveController.OnMove();
                if (!_type.HasFlag(MovementMask.Mouse))
                {
                    player.MoveController.SetNewDirection(_pos + moveController.Vector * 1.5f * player.MoveController.MovementSpeed, _heading);
                }
            }

            if (_type.HasFlag(MovementMask.Vehicle))
            {
                moveController.Vehicle = _vehicle;
                moveController.Unk1 = _unk1;
                moveController.Unk2 = _unk2;
            }
            WorldService.Instance.UpdatePosition(player, _pos, _heading);
            moveController.UpdateLastMove();

            if (player.InParty)
                TeamMoveTaskManager.Instance.Add(player);

            if(_type.HasFlag(MovementMask.StartMove) || _type == 0)
            {
                player.SendPacketNearbyObjects(new SP_Move(player));
            }

            if(_type.HasFlag(MovementMask.Fall))
            {
                moveController.UpdateFalling(_pos.Z);
            }
            else
            {
                moveController.StopFalling();
            }
        }
    }
}
