using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("appearances")]
    public class DBAppearance : DbData
    {
        uint m_playerId;
        byte m_voice = 0;
        int m_RGBskin = 0;
        int m_RGBhair = 0;
        int m_RGBeye = 0;
        int m_RGBlip = 0;
        float m_height = 0;
        byte m_face = 0;
        byte m_hair = 0;
        byte m_decoration = 0;
        byte m_tattoo = 0;
        byte m_faceContour = 0;
        byte m_expression = 0;
        byte m_pupilShape = 0;
        byte m_removeMane = 0;
        int m_RGBrightEye = 0;
        byte m_eyeLashShape = 0;
        byte m_jawline = 0;
        byte m_forehead = 0;
        byte m_eyeHeight = 0;
        byte m_eyeSpace = 0;
        byte m_eyeWidth = 0;
        byte m_eyeSize = 0;
        byte m_eyeShape = 0;
        byte m_eyeAngle = 0;
        byte m_browHeight = 0;
        byte m_browAngle = 0;
        byte m_browShape = 0;
        byte m_nose = 0;
        byte m_noseBridge = 0;
        byte m_noseWidth = 0;
        byte m_noseTip = 0;
        byte m_cheek = 0;
        byte m_lipHeight = 0;
        byte m_mouthSize = 0;
        byte m_lipSize = 0;
        byte m_smile = 0;
        byte m_lipShape = 0;
        byte m_jawHeight = 0;
        byte m_chinJut = 0;
        byte m_earShape = 0;
        byte m_headSize = 0;
        byte m_neck = 0;
        byte m_neckLength = 0;
        byte m_shoulderSize = 0;
        byte m_torso = 0;
        byte m_chest = 0;
        byte m_waist = 0;
        byte m_hips = 0;
        byte m_armThickness = 0;
        byte m_handSize = 0;
        byte m_legThickness = 0;
        byte m_legLength = 0;
        byte m_facialRate = 0;
        byte m_armLength = 0;
        byte m_footSize = 0;
        byte m_shoulders = 0;
        byte m_faceShape = 0;
        byte m_pupilSize = 0;
        byte m_upperTorso = 0;
        byte m_foreArmThickness = 0;
        byte m_handSpan = 0;
        byte m_calfThickness = 0;


        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("voice")]
        public byte Voice { get => m_voice; set { m_voice = value; OnPropertyChanged(); } }
        [DbColumn("rgb_skin")]
        public int RGB_Skin { get => m_RGBskin; set { m_RGBskin = value; OnPropertyChanged(); } }
        [DbColumn("rgb_hair")]
        public int RGB_Hair { get => m_RGBhair; set { m_RGBhair = value; OnPropertyChanged(); } }
        [DbColumn("rgb_eye")]
        public int RGB_Eye { get => m_RGBeye; set { m_RGBeye = value; OnPropertyChanged(); } }
        [DbColumn("rgb_lip")]
        public int RGB_Lip { get => m_RGBlip; set { m_RGBlip = value; OnPropertyChanged(); } }
        [DbColumn("height")]
        public float Height { get => m_height; set { m_height = value; OnPropertyChanged(); } }
        [DbColumn("face")]
        public byte Face { get => m_face; set { m_face = value; OnPropertyChanged(); } }
        [DbColumn("hair")]
        public byte Hair { get => m_hair; set { m_hair = value; OnPropertyChanged(); } }
        [DbColumn("decoration")]
        public byte Decoration { get => m_decoration; set { m_decoration = value; OnPropertyChanged(); } }
        [DbColumn("tattoo")]
        public byte Tattoo { get => m_tattoo; set { m_tattoo = value; OnPropertyChanged(); } }
        [DbColumn("face_contour")]
        public byte FaceContour { get => m_faceContour; set { m_faceContour = value; OnPropertyChanged(); } }
        [DbColumn("expression")]
        public byte Expression { get => m_expression; set { m_expression = value; OnPropertyChanged(); } }
        [DbColumn("pupil_shape")]
        public byte PupilShape { get => m_pupilShape; set { m_pupilShape = value; OnPropertyChanged(); } }
        [DbColumn("remove_mane")]
        public byte RemoveMane { get => m_removeMane; set { m_removeMane = value; OnPropertyChanged(); } }
        [DbColumn("rgb_right_eye")]
        public int RGB_RightEye { get => m_RGBrightEye; set { m_RGBrightEye = value; OnPropertyChanged(); } }
        [DbColumn("eye_lash_shape")]
        public byte EyeLashShape { get => m_eyeLashShape; set { m_eyeLashShape = value; OnPropertyChanged(); } }
        [DbColumn("jawline")]
        public byte Jawline { get => m_jawline; set { m_jawline = value; OnPropertyChanged(); } }
        [DbColumn("forehead")]
        public byte Forehead { get => m_forehead; set { m_forehead = value; OnPropertyChanged(); } }
        [DbColumn("eye_height")]
        public byte EyeHeight { get => m_eyeHeight; set { m_eyeHeight = value; OnPropertyChanged(); } }
        [DbColumn("eye_space")]
        public byte EyeSpace { get => m_eyeSpace; set { m_eyeSpace = value; OnPropertyChanged(); } }
        [DbColumn("eye_width")]
        public byte EyeWidth { get => m_eyeWidth; set { m_eyeWidth = value; OnPropertyChanged(); } }
        [DbColumn("eye_size")]
        public byte EyeSize { get => m_eyeSize; set { m_eyeSize = value; OnPropertyChanged(); } }
        [DbColumn("eye_shape")]
        public byte EyeShape { get => m_eyeShape; set { m_eyeShape = value; OnPropertyChanged(); } }
        [DbColumn("eye_angle")]
        public byte EyeAngle { get => m_eyeAngle; set { m_eyeAngle = value; OnPropertyChanged(); } }
        [DbColumn("brow_height")]
        public byte BrowHeight { get => m_browHeight; set { m_browHeight = value; OnPropertyChanged(); } }
        [DbColumn("brow_angle")]
        public byte BrowAngle { get => m_browAngle; set { m_browAngle = value; OnPropertyChanged(); } }
        [DbColumn("brow_shape")]
        public byte BrowShape { get => m_browShape; set { m_browShape = value; OnPropertyChanged(); } }
        [DbColumn("nose")]
        public byte Nose { get => m_nose; set { m_nose = value; OnPropertyChanged(); } }
        [DbColumn("nose_bridge")]
        public byte NoseBridge { get => m_noseBridge; set { m_noseBridge = value; OnPropertyChanged(); } }
        [DbColumn("nose_width")]
        public byte NoseWidth { get => m_noseWidth; set { m_noseWidth = value; OnPropertyChanged(); } }
        [DbColumn("nose_tip")]
        public byte NoseTip { get => m_noseTip; set { m_noseTip = value; OnPropertyChanged(); } }
        [DbColumn("cheek")]
        public byte Cheek { get => m_cheek; set { m_cheek = value; OnPropertyChanged(); } }
        [DbColumn("lip_height")]
        public byte LipHeight { get => m_lipHeight; set { m_lipHeight = value; OnPropertyChanged(); } }
        [DbColumn("mouth_size")]
        public byte MouthSize { get => m_mouthSize; set { m_mouthSize = value; OnPropertyChanged(); } }
        [DbColumn("lip_size")]
        public byte LipSize { get => m_lipSize; set { m_lipSize = value; OnPropertyChanged(); } }
        [DbColumn("smile")]
        public byte Smile { get => m_smile; set { m_smile = value; OnPropertyChanged(); } }
        [DbColumn("lip_shape")]
        public byte LipShape { get => m_lipShape; set { m_lipShape = value; OnPropertyChanged(); } }
        [DbColumn("jaw_height")]
        public byte JawHeight { get => m_jawHeight; set { m_jawHeight = value; OnPropertyChanged(); } }
        [DbColumn("chin_jut")]
        public byte ChinJut { get => m_chinJut; set { m_chinJut = value; OnPropertyChanged(); } }
        [DbColumn("ear_shape")]
        public byte EarShape { get => m_earShape; set { m_earShape = value; OnPropertyChanged(); } }
        [DbColumn("head_size")]
        public byte HeadSize { get => m_headSize; set { m_headSize = value; OnPropertyChanged(); } }
        [DbColumn("neck")]
        public byte Neck { get => m_neck; set { m_neck = value; OnPropertyChanged(); } }
        [DbColumn("neck_length")]
        public byte NeckLength { get => m_neckLength; set { m_neckLength = value; OnPropertyChanged(); } }
        [DbColumn("shoulder_size")]
        public byte ShoulderSize { get => m_shoulderSize; set { m_shoulderSize = value; OnPropertyChanged(); } }
        [DbColumn("Torso")]
        public byte Torso { get => m_torso; set { m_torso = value; OnPropertyChanged(); } }
        [DbColumn("chest")]
        public byte Chest { get => m_chest; set { m_chest = value; OnPropertyChanged(); } }
        [DbColumn("waist")]
        public byte Waist { get => m_waist; set { m_waist = value; OnPropertyChanged(); } }
        [DbColumn("hips")]
        public byte Hips { get => m_hips; set { m_hips = value; OnPropertyChanged(); } }
        [DbColumn("arm_thickness")]
        public byte ArmThickness { get => m_armThickness; set { m_armThickness = value; OnPropertyChanged(); } }
        [DbColumn("hand_size")]
        public byte HandSize { get => m_handSize; set { m_handSize = value; OnPropertyChanged(); } }
        [DbColumn("leg_thickness")]
        public byte LegThickness { get => m_legThickness; set { m_legThickness = value; OnPropertyChanged(); } }
        [DbColumn("leg_length")]
        public byte LegLength { get => m_legLength; set { m_legLength = value; OnPropertyChanged(); } }
        [DbColumn("facial_rate")]
        public byte FacialRate { get => m_facialRate; set { m_facialRate = value; OnPropertyChanged(); } }
        [DbColumn("arm_length")]
        public byte ArmLength { get => m_armLength; set { m_armLength = value; OnPropertyChanged(); } }
        [DbColumn("foot_size")]
        public byte FootSize { get => m_footSize; set { m_footSize = value; OnPropertyChanged(); } }
        [DbColumn("shoulders")]
        public byte Shoulders { get => m_shoulders; set { m_shoulders = value; OnPropertyChanged(); } }
        [DbColumn("face_shape")]
        public byte FaceShape { get => m_faceShape; set { m_faceShape = value; OnPropertyChanged(); } }
        [DbColumn("pupil_size")]
        public byte PupilSize { get => m_pupilSize; set { m_pupilSize = value; OnPropertyChanged(); } }
        [DbColumn("upper_torso")]
        public byte UpperTorso { get => m_upperTorso; set { m_upperTorso = value; OnPropertyChanged(); } }
        [DbColumn("fore_arm_thickness")]
        public byte ForeArmThickness { get => m_foreArmThickness; set { m_foreArmThickness = value; OnPropertyChanged(); } }
        [DbColumn("hand_span")]
        public byte HandSpan { get => m_handSpan; set { m_handSpan = value; OnPropertyChanged(); } }
        [DbColumn("calf_thickness")]
        public byte CalfThickness { get => m_calfThickness; set { m_calfThickness = value; OnPropertyChanged(); } }

        public DBAppearance() : base()
        {

        }

        public DBAppearance(uint playerId) : base()
        {
            m_playerId = playerId;
        }
    }
}
