using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Move : ServerPacket
    {
        ACreatureObject m_creature;

        public SP_Move(ACreatureObject creature)
        {
            m_creature = creature;
        }

        public override void WritePacket()
        {
            var moveController = m_creature.MoveController;
            WriteUInt(m_creature.ObjectId);
            WritePosition(m_creature.WorldPosition.Position);
            WriteByte(m_creature.WorldPosition.Heading);

            WriteByte((byte)moveController.MovementMask);

            if(moveController.CreatureOwner is PlayerObject)
            {
                if ((moveController.MovementMask & MovementMask.StartMove) == MovementMask.StartMove)
                {
                    if ((moveController.MovementMask & MovementMask.Mouse) == 0)
                    {
                        WritePosition(moveController.Vector);
                    }
                    else
                    {
                        WritePosition(moveController.TargetDest);
                    }
                }
                if ((moveController.MovementMask & MovementMask.Glide) == MovementMask.Glide)
                {
                    WriteByte(moveController.GlideFlag);
                }
                if ((moveController.MovementMask & MovementMask.Vehicle) == MovementMask.Vehicle)
                {
                    WriteInt(moveController.Unk1);
                    WriteInt(moveController.Unk2);
                    WritePosition(moveController.Vector);
                }
                if ((moveController.MovementMask & MovementMask.StartMoveNew) == MovementMask.StartMoveNew)
                {
                    if ((moveController.MovementMask & MovementMask.Mouse) == 0)
                    {
                        WritePosition(moveController.Vector);
                    }
                    else
                    {
                        WritePosition(moveController.TargetDest);
                    }
                    WriteByte(moveController.Heading);// heading
                }
            }
            else if((moveController.MovementMask & MovementMask.StartMove) == MovementMask.StartMove)
            {
                WritePosition(moveController.TargetDest);
            }
            else if((moveController.MovementMask & MovementMask.NpcRunSlow) == MovementMask.NpcRunSlow || (moveController.MovementMask & MovementMask.NpcWalkFast) == MovementMask.NpcWalkFast)
            {
                WritePosition(moveController.TargetDest);
                WriteByte(moveController.Heading);
            }
            if (moveController.TargetDest.X == 0 && moveController.TargetDest.Y == 0)
            {

            }
        }
    }
}
