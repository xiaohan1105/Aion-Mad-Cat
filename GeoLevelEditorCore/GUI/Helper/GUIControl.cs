using GeoLevelEditorCore.Logic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GeoLevelEditorCore.GUI.Helper
{
    public static class GUIControl
    {

        //UIWasUsed needs to be resettet each updated period to false.
        //It is useful for other parts of the program so they know they are obscured by UI and don't trigger actions.
        public static bool UIElementEngaged { get; set; } = false;
        public static bool UIWasMouseAction { get; set; } = false;
        public static bool UIWasUsed { get; set; } = false;
        private static Vector2 mousePosition = Vector2.Zero;
        public static int ScreenWidth;
        public static int ScreenHeight;

        public static void Initialize(int width, int height)
        {
            ScreenWidth = width;
            ScreenHeight = height;
        }

        public static void Update()
        {
            UIWasUsed = false;
            UIWasMouseAction = false;

            mousePosition.X = Input.MouseState.X;
            mousePosition.Y = Input.MouseState.Y;
        }

        public static void UpdateResolution(int width, int height)
        {
            ScreenWidth = width;
            ScreenHeight = height;
        }

        public static bool IsLMBPressed => Input.IsLMBPressed;
        public static bool WasLMBClicked => Input.WasLMBClicked;

        public static Vector2 MousePosition => mousePosition;

    }
}
