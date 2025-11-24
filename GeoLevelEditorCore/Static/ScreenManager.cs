using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using GeoLevelEditorCore.Logic;
using GeoLevelEditorCore.Render;
using GeoLevelEditorCore.GUI.Renderer;
using System;
using GeoLevelEditorCore.GUI.Helper;
using System.Diagnostics;

namespace GeoLevelEditorCore.Static
{
    /// <summary>
    /// Manages our different screens and passes information accordingly
    /// </summary>
    public class ScreenManager
    {
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //  VARIABLES
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        private DebugScreen _debug;
        private MainLogic _mainLogic;
        private GUIRenderer _guiRenderer;
        private Renderer _renderer;

        public MainLogic MainLogic => _mainLogic;

        //private bool _wasInactive = true;
        
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //  FUNCTIONS
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Initialize(GraphicsDevice graphicsDevice)
        {
            _debug.Initialize(graphicsDevice);
            _mainLogic.Initialize(graphicsDevice);
            _guiRenderer.Initialize(graphicsDevice, ViewerSettings.g_ScreenWidth, ViewerSettings.g_ScreenHeight);
            GuiLogicSample.Instance.Initialize(_mainLogic);
            _renderer.Initialize(graphicsDevice);
        }

        //Update per frame
        public void Update(GameTime gameTime, bool isActive)
        {
            //if (!isActive)
            //{
            //    _wasInactive = true;
            //    return;
            //}

            //if (_wasInactive)
            //{
            //    Input.mouseLastState = Mouse.GetState();
            //    _wasInactive = false;
            //}


            Input.Update(gameTime);

            GuiLogicSample.Instance.Update(gameTime);
            _mainLogic.Update(gameTime);

            _debug.Update(gameTime);
        }

        //Load content
        public void Load(ContentManager content, GraphicsDevice graphicsDevice)
        {
            _debug = new DebugScreen();
            _debug.LoadContent(content);

            _mainLogic = new MainLogic();

            _guiRenderer = new GUIRenderer();
            _guiRenderer.Load(content);

            GuiLogicSample.Instance.Load(content);
            
            _renderer = new Renderer();
        }

        public void Unload(ContentManager content)
        {
            content.Dispose();
        }
        
        public void Draw(GameTime gameTime)
        {
            _renderer.Draw(_mainLogic.Camera, _mainLogic, gameTime);

            //Our renderer gives us information on what id is currently hovered over so we can update / manipulate objects in the logic functions
            _debug.Draw(gameTime);
            _guiRenderer.Draw(GuiLogicSample.Instance.getCanvas());
        }

        public void UpdateProjection()
        {
            _mainLogic.UpdateProjection();
        }
    }
}
