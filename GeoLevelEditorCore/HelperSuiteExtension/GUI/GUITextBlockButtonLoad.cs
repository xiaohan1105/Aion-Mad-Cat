using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GeoLevelEditorCore.GUI;
using GeoLevelEditorCore.GUI.Helper;
using GeoLevelEditorCore.GUI.Renderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GeoLevelEditorCore.HelperSuiteExtension.GUI
{
    public class GUITextBlockButtonLoad : GUITextBlock
    {
        public bool Toggle;

        private static readonly float ButtonBorder = 2;

        private static readonly Color HoverColor = Color.Tomato;

        private bool _isHovered;

        private short _isLoaded; //0 -> 1 -> 2

        public MethodInfo ButtonMethod;
        public object[] ButtonMethodArgs;
        public Object ButtonObject;

        //Load
        private Task _loadTaskReference;
        private CancellationTokenSource _cancellation;
        public object LoadedObject;
        private StringBuilder _loadingString = new StringBuilder(100);


        public GUITextBlockButtonLoad(GUIStyle guitStyle, string text, string loadingText = "Loading...") : this(
            position: Vector2.Zero,
            dimensions: guitStyle.DimensionsStyle,
            text: text,
            loadingText: loadingText,
            font: guitStyle.TextFontStyle,
            blockColor: guitStyle.BlockColorStyle,
            textColor: guitStyle.TextColorStyle,
            textAlignment: guitStyle.TextButtonAlignmentStyle,
            textBorder: guitStyle.TextBorderStyle,
            layer: 0,
            alignment: guitStyle.GuiAlignmentStyle,
            parentDimensions: guitStyle.ParentDimensionsStyle)
        { }

        public GUITextBlockButtonLoad(Vector2 position, Vector2 dimensions, String text, string loadingText, SpriteFont font, Color blockColor, Color textColor, GUIStyle.TextAlignment textAlignment = GUIStyle.TextAlignment.Center, Vector2 textBorder = default(Vector2), int layer = 0, GUIStyle.GUIAlignment alignment = GUIStyle.GUIAlignment.None, Vector2 parentDimensions = default(Vector2)) : base(position, dimensions, text, font, blockColor, textColor, textAlignment, textBorder, layer)
        {
            _loadingString.Append(loadingText);
        }

        public void SetButtonMethod(Object obj, string method, object[] args = null)
        {
            ButtonObject = obj;
            ButtonMethod = ButtonObject.GetType().GetMethod(method);

            int argsC = 2;
            if (args != null)
                argsC += args.Length;

            ButtonMethodArgs = new object[argsC];
            ButtonMethodArgs[0] = _loadTaskReference;
            ButtonMethodArgs[1] = _cancellation;
            for (int i = 2; i < argsC; i++)
            {
                ButtonMethodArgs[i] = args[i];
            }
        }


        public override void Draw(GUIRenderer guiRenderer, Vector2 parentPosition, Vector2 mousePosition)
        {
            guiRenderer.DrawQuad(parentPosition + Position, Dimensions, Color.DimGray);
            guiRenderer.DrawQuad(parentPosition + Position + Vector2.One * ButtonBorder, Dimensions - 2 * Vector2.One * ButtonBorder, _isHovered ? HoverColor : BlockColor);
            guiRenderer.DrawText(parentPosition + Position + _fontPosition, _isLoaded == 1 ? _loadingString : Text, TextFont, TextColor);
        }

        public override void Update(GameTime gameTime, Vector2 mousePosition, Vector2 parentPosition)
        {
            bool breaking = false;
            base.Update(gameTime, mousePosition, parentPosition);
            if (_loadTaskReference != null)
            {
                _isLoaded = (short)(_loadTaskReference.IsCompleted ? 2 : _loadTaskReference.IsCanceled ? 0 : 1);

                if (_isLoaded == 2)
                {
                    if (_loadTaskReference.IsFaulted)
                    {
                        _isLoaded = 0;
                    }
                }
                else
                {
                    breaking = true;
                }
            }
            else
            {
                _isLoaded = 0;
            }

            _isHovered = false;

            Vector2 bound1 = Position + parentPosition;
            Vector2 bound2 = bound1 + Dimensions;

            if (mousePosition.X >= bound1.X && mousePosition.Y >= bound1.Y && mousePosition.X < bound2.X &&
                mousePosition.Y < bound2.Y)
            {
                _isHovered = true;

                if (!GUIControl.WasLMBClicked || breaking) return;

                GUIControl.UIWasUsed = true;

                _cancellation?.Cancel();

                if (ButtonObject != null)
                {
                    if (ButtonMethod != null) ButtonMethod.Invoke(ButtonObject, ButtonMethodArgs);

                    _loadTaskReference = (Task)ButtonMethodArgs[0];
                    _cancellation = (CancellationTokenSource)ButtonMethodArgs[1];
                }
            }
        }
    }
}
