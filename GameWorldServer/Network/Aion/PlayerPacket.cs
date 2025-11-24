using Common.Models.Enums;
using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;

namespace GameWorldServer.Network.Aion
{
    public class PlayerPacket
    {
        public static void WritePlayerTemplate(ServerPacket pkt, PlayerTemplate template)
        {
            pkt.WriteUInt(template.Id);
            pkt.WriteString(template.Name, 52);

            pkt.WriteInt((int)template.Gender);
            pkt.WriteInt((int)template.Race);
            pkt.WriteInt((int)template.Class);

            pkt.WriteInt(template.Appearance.Voice);
            // appearance
            WriteAppearance(pkt, template);

            pkt.WriteByte(0); // May be accesslevel
            pkt.WriteShort(0); // unk
            pkt.WriteFloat(template.Appearance.Height);

            pkt.WriteInt(template.ModelId);
            pkt.WriteInt(template.WorldId);
            pkt.WriteFloat(template.X);
            pkt.WriteFloat(template.Y);
            pkt.WriteFloat(template.Z);
            pkt.WriteInt(template.Heading);

            pkt.WriteShort(template.Level);
            pkt.WriteShort(0);
            pkt.WriteInt(template.NameTitle);//title

            pkt.Skip(86); // Legion Info

            pkt.WriteShort(0);
            pkt.WriteInt(0);

            int itemLength = 0;
            foreach (var item in template.Items)
            {
                if (itemLength >= 208)
                    break;
                if (item.Template.ArmorType != ArmorType.NoArmor && item.Template.WeaponType != WeaponType.NoWeapon)
                    continue;
                pkt.WriteByte(1);
                pkt.WriteInt(item.TemplateId);
                pkt.WriteInt(item.Godstone?.TemplateId ?? 0); // Godstone template id
                pkt.WriteColor(item.Color);
                itemLength += 13;
            }

            pkt.Skip(208 - itemLength);
        }
        public static void WriteAppearance(ServerPacket pkt, PlayerTemplate template)
        {
            pkt.WriteInt(template.Appearance.RGB_Skin);
            pkt.WriteInt(template.Appearance.RGB_Hair);
            pkt.WriteInt(template.Appearance.RGB_Eye);
            pkt.WriteInt(template.Appearance.RGB_Lip);
            pkt.WriteByte(template.Appearance.Face);
            pkt.WriteByte(template.Appearance.Hair);
            pkt.WriteByte(template.Appearance.Decoration);
            pkt.WriteByte(template.Appearance.Tattoo);
            pkt.WriteByte(template.Appearance.FaceContour);
            pkt.WriteByte(template.Appearance.Expression);
            pkt.WriteByte(template.Appearance.PupilShape);
            pkt.WriteByte(template.Appearance.RemoveMane);
            pkt.WriteInt(template.Appearance.RGB_RightEye);
            pkt.WriteByte(template.Appearance.EyeLashShape);
            pkt.WriteByte((byte)(template.Gender == Gender.Female ? 6 : 5));
            pkt.WriteByte(template.Appearance.Jawline);
            pkt.WriteByte(template.Appearance.Forehead);
            pkt.WriteByte(template.Appearance.EyeHeight);
            pkt.WriteByte(template.Appearance.EyeSpace);
            pkt.WriteByte(template.Appearance.EyeWidth);
            pkt.WriteByte(template.Appearance.EyeSize);
            pkt.WriteByte(template.Appearance.EyeShape);
            pkt.WriteByte(template.Appearance.EyeAngle);
            pkt.WriteByte(template.Appearance.BrowHeight);
            pkt.WriteByte(template.Appearance.BrowAngle);
            pkt.WriteByte(template.Appearance.BrowShape);
            pkt.WriteByte(template.Appearance.Nose);
            pkt.WriteByte(template.Appearance.NoseBridge);
            pkt.WriteByte(template.Appearance.NoseWidth);
            pkt.WriteByte(template.Appearance.NoseTip);
            pkt.WriteByte(template.Appearance.Cheek);
            pkt.WriteByte(template.Appearance.LipHeight);
            pkt.WriteByte(template.Appearance.MouthSize);
            pkt.WriteByte(template.Appearance.LipSize);
            pkt.WriteByte(template.Appearance.Smile);
            pkt.WriteByte(template.Appearance.LipShape);
            pkt.WriteByte(template.Appearance.JawHeight);
            pkt.WriteByte(template.Appearance.ChinJut);
            pkt.WriteByte(template.Appearance.EarShape);
            pkt.WriteByte(template.Appearance.HeadSize);
            pkt.WriteByte(template.Appearance.Neck);
            pkt.WriteByte(template.Appearance.NeckLength);
            pkt.WriteByte(template.Appearance.ShoulderSize);
            pkt.WriteByte(template.Appearance.Torso);
            pkt.WriteByte(template.Appearance.Chest);
            pkt.WriteByte(template.Appearance.Waist);
            pkt.WriteByte(template.Appearance.Hips);
            pkt.WriteByte(template.Appearance.ArmThickness);
            pkt.WriteByte(template.Appearance.HandSize);
            pkt.WriteByte(template.Appearance.LegThickness);
            pkt.WriteByte(template.Appearance.LegLength);
            pkt.WriteByte(template.Appearance.FacialRate);
            pkt.WriteByte(0);
            pkt.WriteByte(template.Appearance.ArmLength);
            pkt.WriteByte(template.Appearance.FootSize);
            pkt.WriteByte(template.Appearance.Shoulders);
            pkt.WriteByte(template.Appearance.FaceShape);
            pkt.WriteByte(template.Appearance.PupilSize);
            pkt.WriteByte(template.Appearance.UpperTorso);
            pkt.WriteByte(template.Appearance.ForeArmThickness);
            pkt.WriteByte(template.Appearance.HandSpan);
            pkt.WriteByte(template.Appearance.CalfThickness);
        }
    }
}
