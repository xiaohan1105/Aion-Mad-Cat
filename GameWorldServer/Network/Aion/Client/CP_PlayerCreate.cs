using Common.Models.Enums;
using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_PlayerCreate : ClientPacket
    {
        PlayerCreateResponse m_response = PlayerCreateResponse.Failed;
        DBAppearance m_dbAppearance;
        PlayerClass m_class;
        bool m_create, m_jumping;
        string m_name;
        Gender m_gender;
        Race m_race;
        public override void ReadProcessPacket()
        {
            int KeyWorld2 = ReadInt();
            if (KeyWorld2 != Connection.Account.SessionKey.KeyWorld2)
            {
                Log.Hack("Attempt to create character with wrong KeyWorld2!");
                Connection.Close();
                return;
            }

            var value = ReadString();

            m_name = Utility.ConvertCharacterName(ReadString(52));
            m_gender = (Gender)ReadInt();
            m_race = (Race)ReadInt();
            m_class = (PlayerClass)ReadInt();

            m_dbAppearance = new DBAppearance();
            m_dbAppearance.Voice = (byte)ReadInt();
            m_dbAppearance.RGB_Skin = ReadInt();
            m_dbAppearance.RGB_Hair = ReadInt();
            m_dbAppearance.RGB_Eye = ReadInt();
            m_dbAppearance.RGB_Lip = ReadInt();
            m_dbAppearance.Face = ReadByte();
            m_dbAppearance.Hair = ReadByte();
            m_dbAppearance.Decoration = ReadByte();
            m_dbAppearance.Tattoo = ReadByte();
            m_dbAppearance.FaceContour = ReadByte();
            m_dbAppearance.Expression = ReadByte();
            m_dbAppearance.PupilShape = ReadByte();
            m_dbAppearance.RemoveMane = ReadByte();
            m_dbAppearance.RGB_RightEye = ReadInt();
            m_dbAppearance.EyeLashShape = ReadByte();
            ReadByte();
            m_dbAppearance.Jawline = ReadByte();
            m_dbAppearance.Forehead = ReadByte();
            m_dbAppearance.EyeHeight = ReadByte();
            m_dbAppearance.EyeSpace = ReadByte();
            m_dbAppearance.EyeWidth = ReadByte();
            m_dbAppearance.EyeSize = ReadByte();
            m_dbAppearance.EyeShape = ReadByte();
            m_dbAppearance.EyeAngle = ReadByte();
            m_dbAppearance.BrowHeight = ReadByte();
            m_dbAppearance.BrowAngle = ReadByte();
            m_dbAppearance.BrowShape = ReadByte();
            m_dbAppearance.Nose = ReadByte();
            m_dbAppearance.NoseBridge = ReadByte();
            m_dbAppearance.NoseWidth = ReadByte();
            m_dbAppearance.NoseTip = ReadByte();
            m_dbAppearance.Cheek = ReadByte();
            m_dbAppearance.LipHeight = ReadByte();
            m_dbAppearance.MouthSize = ReadByte();
            m_dbAppearance.LipSize = ReadByte();
            m_dbAppearance.Smile = ReadByte();
            m_dbAppearance.LipShape = ReadByte();
            m_dbAppearance.JawHeight = ReadByte();
            m_dbAppearance.ChinJut = ReadByte();
            m_dbAppearance.EarShape = ReadByte();
            m_dbAppearance.HeadSize = ReadByte();
            m_dbAppearance.Neck = ReadByte();
            m_dbAppearance.NeckLength = ReadByte();
            m_dbAppearance.ShoulderSize = ReadByte();
            m_dbAppearance.Torso = ReadByte();
            m_dbAppearance.Chest = ReadByte();
            m_dbAppearance.Waist = ReadByte();
            m_dbAppearance.Hips = ReadByte();
            m_dbAppearance.ArmThickness = ReadByte();
            m_dbAppearance.HandSize = ReadByte();
            m_dbAppearance.LegThickness = ReadByte();
            m_dbAppearance.LegLength = ReadByte();
            m_dbAppearance.FacialRate = ReadByte();
            ReadByte();
            m_dbAppearance.ArmLength = ReadByte();
            m_dbAppearance.FootSize = ReadByte();
            m_dbAppearance.Shoulders = ReadByte();
            m_dbAppearance.FaceShape = ReadByte();
            m_dbAppearance.PupilSize = ReadByte();
            m_dbAppearance.UpperTorso = ReadByte();
            m_dbAppearance.ForeArmThickness = ReadByte();
            m_dbAppearance.HandSpan = ReadByte();
            m_dbAppearance.CalfThickness = ReadByte();

            ReadByte();
            ReadByte();
            ReadByte();

            m_dbAppearance.Height = ReadFloat();

            m_create = ReadByte() == 1;
            m_jumping = ReadByte() == 1;
        }

        public override void RunProcessPacket()
        {
            m_response = PlayerCreateResponse.Failed;
            PlayerTemplate template = null;
            if (m_create)
            {
                m_response = PlayerCreateResponse.CharacterCreate;
            }
            else
            {
                m_response = PlayerService.CreatePlayerTemplate(Connection.Account, m_name, m_gender, m_race, m_class, m_jumping, m_dbAppearance, out template);
            }
            Connection.SendPacket(new SP_PlayerCreate(template, m_response));
        }
    }
}
