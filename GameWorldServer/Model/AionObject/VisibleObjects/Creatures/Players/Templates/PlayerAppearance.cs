using GameWorldServer.Database.Model;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    public class PlayerAppearance
    {
        #region Variables
        protected DBAppearance m_dBAppearance;
        #endregion
        #region Properties
        public DBAppearance DBAppearance => m_dBAppearance;
        public uint PlayerId => m_dBAppearance.PlayerId;
        public byte Voice => m_dBAppearance.Voice;
        public int RGB_Skin => m_dBAppearance.RGB_Skin;
        public int RGB_Hair => m_dBAppearance.RGB_Hair;
        public int RGB_Eye => m_dBAppearance.RGB_Eye;
        public int RGB_Lip => m_dBAppearance.RGB_Lip;
        public float Height => m_dBAppearance.Height;
        public byte Face => m_dBAppearance.Face;
        public byte Hair => m_dBAppearance.Hair;
        public byte Decoration => m_dBAppearance.Decoration;
        public byte Tattoo => m_dBAppearance.Tattoo;
        public byte FaceContour => m_dBAppearance.FaceContour;
        public byte Expression => m_dBAppearance.Expression;
        public byte PupilShape => m_dBAppearance.PupilShape;
        public byte RemoveMane => m_dBAppearance.RemoveMane;
        public int RGB_RightEye => m_dBAppearance.RGB_RightEye;
        public byte EyeLashShape => m_dBAppearance.EyeLashShape;
        public byte Jawline => m_dBAppearance.Jawline;
        public byte Forehead => m_dBAppearance.Forehead;
        public byte EyeHeight => m_dBAppearance.EyeHeight;
        public byte EyeSpace => m_dBAppearance.EyeSpace;
        public byte EyeWidth => m_dBAppearance.EyeWidth;
        public byte EyeSize => m_dBAppearance.EyeSize;
        public byte EyeShape => m_dBAppearance.EyeShape;
        public byte EyeAngle => m_dBAppearance.EyeAngle;
        public byte BrowHeight => m_dBAppearance.BrowHeight;
        public byte BrowAngle => m_dBAppearance.BrowAngle;
        public byte BrowShape => m_dBAppearance.BrowShape;
        public byte Nose => m_dBAppearance.Nose;
        public byte NoseBridge => m_dBAppearance.NoseBridge;
        public byte NoseWidth => m_dBAppearance.NoseWidth;
        public byte NoseTip => m_dBAppearance.NoseTip;
        public byte Cheek => m_dBAppearance.Cheek;
        public byte LipHeight => m_dBAppearance.LipHeight;
        public byte MouthSize => m_dBAppearance.MouthSize;
        public byte LipSize => m_dBAppearance.LipSize;
        public byte Smile => m_dBAppearance.Smile;
        public byte LipShape => m_dBAppearance.LipShape;
        public byte JawHeight => m_dBAppearance.JawHeight;
        public byte ChinJut => m_dBAppearance.ChinJut;
        public byte EarShape => m_dBAppearance.EarShape;
        public byte HeadSize => m_dBAppearance.HeadSize;
        public byte Neck => m_dBAppearance.Neck;
        public byte NeckLength => m_dBAppearance.NeckLength;
        public byte ShoulderSize => m_dBAppearance.ShoulderSize;
        public byte Torso => m_dBAppearance.Torso;
        public byte Chest => m_dBAppearance.Chest;
        public byte Waist => m_dBAppearance.Waist;
        public byte Hips => m_dBAppearance.Hips;
        public byte ArmThickness => m_dBAppearance.ArmThickness;
        public byte HandSize => m_dBAppearance.HandSize;
        public byte LegThickness => m_dBAppearance.LegThickness;
        public byte LegLength => m_dBAppearance.LegLength;
        public byte FacialRate => m_dBAppearance.FacialRate;
        public byte ArmLength => m_dBAppearance.ArmLength;
        public byte FootSize => m_dBAppearance.FootSize;
        public byte Shoulders => m_dBAppearance.Shoulders;
        public byte FaceShape => m_dBAppearance.FaceShape;
        public byte PupilSize => m_dBAppearance.PupilSize;
        public byte UpperTorso => m_dBAppearance.UpperTorso;
        public byte ForeArmThickness => m_dBAppearance.ForeArmThickness;
        public byte HandSpan => m_dBAppearance.HandSpan;
        public byte CalfThickness => m_dBAppearance.CalfThickness;
        #endregion
        public PlayerAppearance(DBAppearance dBAppearance)
        {
            m_dBAppearance = dBAppearance;
        }

        public PlayerAppearance(uint playerId)
        {
            m_dBAppearance = new DBAppearance(playerId);
        }
    }
}
