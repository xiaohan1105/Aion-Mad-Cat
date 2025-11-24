using Common.Models.Enums;
using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Guilds.Enums;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerDetails : ServerPacket
    {
        PlayerObject m_player;
        public SP_PlayerDetails(PlayerObject player)
        {
            m_player = player;
        }
        public override void WritePacket()
        {
            WritePosition(m_player.WorldPosition.Position);
            WriteUInt(m_player.ObjectId);

            WriteInt(m_player.ModelId);
            WriteInt(m_player.PlayerController.RideRobotId);//Robot Id
            WriteInt(m_player.TransformController.TransformModelId); // Transformed Model ID

            WriteShort(0);
            WriteShort(0);
            WriteLong(0);
            WriteLong(0);
            WriteInt(0);

            WriteByte(0);

            WriteByte((byte)m_player.Race);
            WriteByte((byte)m_player.PlayerClass);
            WriteByte((byte)m_player.Gender);

            WriteShort((short)m_player.State); // State
            WriteLong(0); // unknown

            WriteByte(m_player.WorldPosition.Heading);

            WriteString(m_player.Name);

            WriteShort(m_player.PlayerTemplate.NameTitle);//title
            WriteShort(0); // mentor
            WriteUShort(m_player.CastingSkillId); // CastingSkillId

            if (m_player.Guild != null)
            {
                WriteUInt(m_player.Guild.Id);
                WriteByte(m_player.Guild.Emblem.EmblemId);
                WriteByte((byte)m_player.Guild.Emblem.Type);
                WriteByte((byte)(m_player.Guild.Emblem.Type == GuildEmblemType.Default ? 0x00 : 0xFF));
                WriteByte(m_player.Guild.Emblem.ColorR);
                WriteByte(m_player.Guild.Emblem.ColorG);
                WriteByte(m_player.Guild.Emblem.ColorB);
                WriteString(m_player.Guild.Name);
            }
            else
            {
                WriteLong(0);
                WriteInt(0);
            }

            WriteByte(m_player.CreatureStats.HealthPercent);//hp
            WriteUShort((ushort)m_player.PlayerStats.DamagePoint);//dp
            WriteByte(0);

            EquipmentSlot mask = EquipmentSlot.None;
            IEnumerable<ItemObject> Equipment = m_player.Equipment.AppearanceItems;
            foreach (ItemObject item in Equipment)
            {
                switch (item.EquipSlot)
                {
                    case EquipmentSlot.EitherHand:
                        mask |= EquipmentSlot.MainHand;
                        break;
                    default:
                        mask |= item.EquipSlot;
                        break;
                }
            }

            WriteUInt((uint)mask);

            foreach (ItemObject item in Equipment)
            {
                WriteInt(item.ModelId);
                WriteInt(item.Godstone?.TemplateId ?? 0);
                WriteColor(item.Color);
                WriteInt(item.EffectMask);
            }

            WriteInt(m_player.Appearance.RGB_Skin);
            WriteInt(m_player.Appearance.RGB_Hair);
            WriteInt(m_player.Appearance.RGB_Eye);
            WriteInt(m_player.Appearance.RGB_Lip);
            WriteByte(m_player.Appearance.Face);
            WriteByte(m_player.Appearance.Hair);
            WriteByte(m_player.Appearance.Decoration);
            WriteByte(m_player.Appearance.Tattoo);
            WriteByte(m_player.Appearance.FaceContour);
            WriteByte(m_player.Appearance.Expression);
            WriteByte(m_player.Appearance.PupilShape);
            WriteByte(m_player.Appearance.RemoveMane);
            WriteInt(m_player.Appearance.RGB_RightEye);
            WriteByte(m_player.Appearance.EyeLashShape);
            WriteByte((byte)(m_player.Gender == Gender.Female ? 6 : 5));
            WriteByte(m_player.Appearance.Jawline);
            WriteByte(m_player.Appearance.Forehead);
            WriteByte(m_player.Appearance.EyeHeight);
            WriteByte(m_player.Appearance.EyeSpace);
            WriteByte(m_player.Appearance.EyeWidth);
            WriteByte(m_player.Appearance.EyeSize);
            WriteByte(m_player.Appearance.EyeShape);
            WriteByte(m_player.Appearance.EyeAngle);
            WriteByte(m_player.Appearance.BrowHeight);
            WriteByte(m_player.Appearance.BrowAngle);
            WriteByte(m_player.Appearance.BrowShape);
            WriteByte(m_player.Appearance.Nose);
            WriteByte(m_player.Appearance.NoseBridge);
            WriteByte(m_player.Appearance.NoseWidth);
            WriteByte(m_player.Appearance.NoseTip);
            WriteByte(m_player.Appearance.Cheek);
            WriteByte(m_player.Appearance.LipHeight);
            WriteByte(m_player.Appearance.MouthSize);
            WriteByte(m_player.Appearance.LipSize);
            WriteByte(m_player.Appearance.Smile);
            WriteByte(m_player.Appearance.LipShape);
            WriteByte(m_player.Appearance.JawHeight);
            WriteByte(m_player.Appearance.ChinJut);
            WriteByte(m_player.Appearance.EarShape);
            WriteByte(m_player.Appearance.HeadSize);
            WriteByte(m_player.Appearance.Neck);
            WriteByte(m_player.Appearance.NeckLength);
            WriteByte(m_player.Appearance.ShoulderSize);
            WriteByte(m_player.Appearance.Torso);
            WriteByte(m_player.Appearance.Chest);
            WriteByte(m_player.Appearance.Waist);
            WriteByte(m_player.Appearance.Hips);
            WriteByte(m_player.Appearance.ArmThickness);
            WriteByte(m_player.Appearance.HandSize);
            WriteByte(m_player.Appearance.LegThickness);
            WriteByte(m_player.Appearance.LegLength);
            WriteByte(m_player.Appearance.FacialRate);
            WriteByte(0);
            WriteByte(m_player.Appearance.ArmLength);
            WriteByte(m_player.Appearance.FootSize);
            WriteByte(m_player.Appearance.Shoulders);
            WriteByte(m_player.Appearance.FaceShape);
            WriteByte(m_player.Appearance.PupilSize);
            WriteByte(m_player.Appearance.UpperTorso);
            WriteByte(m_player.Appearance.ForeArmThickness);
            WriteByte(m_player.Appearance.HandSpan);
            WriteByte(m_player.Appearance.CalfThickness);

            WriteByte(m_player.Appearance.Voice);
            WriteFloat(m_player.Appearance.Height);

            WriteFloat(0.25f); // Scale
            WriteFloat(2f); // Gravity
            WriteFloat(m_player.MoveController.MovementSpeed);

            WriteUShort((ushort)m_player.CreatureStats.AttackDelay.Base);
            WriteUShort((ushort)m_player.CreatureStats.AttackDelay.Value);
            WriteByte((byte)TeleportAnimation.Beam);

            WriteString(""); // Player Store Message

            WriteFloat(0); WriteFloat(0); WriteFloat(0);
            WritePosition(m_player.MoveController.TargetDest);
            WriteByte(0); // Move Type

            if (m_player.PlayerMoveController.IsInAirlineFly)
            {
                var flyPath = m_player.PlayerMoveController.AirlineFlyPath;
                WriteInt(flyPath.FlightPathGroupId);
                WriteInt(flyPath.Distance);
            }

            WriteByte((byte)m_player.VisualState); // Visual State
            WriteString("Xitaaa"); // Note

            WriteShort(m_player.Level);
            WriteShort(m_player.ClientSetting.Display); // Display Permission
            WriteShort((short)m_player.ClientSetting.Deny); // Deny permission
            WriteShort((short)m_player.AbyssRank.Rank); // Abyss Rank

            WriteShort(0);
            WriteInt(0x08);
            WriteUInt(m_player.TargetObjId);

            WriteByte(0);// suspect id

            WriteInt(0);// Abbey Return Bonus 1 - true, 0 - false

            WriteByte(0);// Mentor

            WriteInt(0);//House Owner Id
            WriteInt(0);// Abbey Return Buff ID 1 -Normal, 2 - New, 3 Return, Name Title Ids 4 Green Diamond, 5 Blue Diamond, 6 Purple Diamond, 7 Yellow Diamond, 8 Orange Diamond, 9 Red Diamond, 10 Crown

            WriteInt(0);
            WriteByte((byte)(m_player.Race == Race.PcLight ? 3 : 5));

            WriteBytes(new byte[7]);
        }
    }
}
