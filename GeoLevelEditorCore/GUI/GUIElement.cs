using GeoLevelEditorCore.GUI.Helper;
using GeoLevelEditorCore.GUI.Renderer;
using Microsoft.Xna.Framework;

namespace GeoLevelEditorCore.GUI
{
    public abstract class GUIElement
    {
        public Vector2 Position;
        public Vector2 OffsetPosition;
        public Vector2 ParentDimensions;
        public bool IsHidden;
        public virtual Vector2 Dimensions { get; set; }
        public abstract void Draw(GUIRenderer guiRenderer, Vector2 parentPosition, Vector2 mousePosition);
        public abstract void ParentResized(Vector2 dimensions);
        public abstract int Layer { get; set; }
        public abstract void Update(GameTime gameTime, Vector2 mousePosition, Vector2 parentPosition);
        //{
        //    Vector2 bound1 = Position + parentPosition;
        //    Vector2 bound2 = bound1 + Dimensions;

        //    if (mousePosition.X >= bound1.X && mousePosition.Y >= bound1.Y && mousePosition.X < bound2.X &&
        //        mousePosition.Y < bound2.Y)
        //    {
        //        if (!GUIControl.WasLMBClicked && !GUIControl.IsLMBPressed) return;

        //        GUIControl.UIWasMouseAction = true;
        //    }
        //}
        public abstract GUIStyle.GUIAlignment Alignment { get; set; }
    }
}