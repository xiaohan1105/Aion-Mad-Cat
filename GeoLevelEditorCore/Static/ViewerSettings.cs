using Microsoft.Xna.Framework;

namespace GeoLevelEditorCore.Static
{
    public static class ViewerSettings
    {
        public static int ShowDisplayInfo = 3;

        public static int g_ScreenWidth = 1024;
        public static int g_ScreenHeight = 720;
        public static bool ui_DrawUI = true;

        public static bool ui_debug = true;
        public static bool d_log = true;

        public static Color bgColor = Color.CornflowerBlue;
        public static bool fogEnabled = true;
        public static Vector3 fogColor = new Vector3(0.5f, 0.5f, 0.5f);
        public static float fogStart = 10f;
        public static float fogEnd = 1500f;
        public static float g_FarPlane = 8192f;
        public static bool RotateOrbit = true;
        public static bool m_orientationy = true;
        public static float m_size = 1;
        public static float m_roughness = 0.8f;
        public static float m_metallic = 0.0f;

        public static bool ShowTerrain = true;
        public static bool ShowMesh = true;
        public static bool ShowDeleted = false;
        public static bool ShowNames = true;
        public static bool ShowZones = false;
        public static bool ShowNavMesh = false;
        public static bool ShowNavMeshGrid = false;
    }
}
