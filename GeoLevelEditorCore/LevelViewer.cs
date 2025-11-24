using System;
using GeoEngineCore.Models;
using GeoLevelEditorCore.Component;
using GeoLevelEditorCore.Logic;
using GeoLevelEditorCore.Static;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using NavEngineCore;
using NavEngineCore.NavMesh;

namespace GeoLevelEditorCore
{
    public class LevelViewer : Game
    {
        readonly GraphicsDeviceManager _graphics;

        Vector2 oldSize;

        private ScreenManager _screenManager;
        public bool _isActive = true;

        public ScreenManager ScreenManager => _screenManager;

        public LevelViewer()
        {
            Content.RootDirectory = "Content";

            _graphics = new GraphicsDeviceManager(this);
            //Set up graphics properties, no vsync, no framelock
            _graphics.SynchronizeWithVerticalRetrace = false;

            //Size of our application / starting back buffer
            _graphics.PreferredBackBufferWidth = ViewerSettings.g_ScreenWidth;
            _graphics.PreferredBackBufferHeight = ViewerSettings.g_ScreenHeight;

            //_graphics.IsFullScreen = true;
            _graphics.ApplyChanges();

            oldSize = new Vector2(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);

            _graphics.ApplyChanges();

            //Mouse should not disappear
            IsMouseVisible = true;

            //Window settings
            Window.AllowUserResizing = true;
            Window.IsBorderless = false;

            _screenManager = new ScreenManager();

            //Update all our rendertargets when we resize
            Window.ClientSizeChanged += ClientChangedWindowSize;

            //Update framerate etc. when not the active window
            Activated += IsActivated;
            Deactivated += IsDeactivated;
        }
        private void IsActivated(object sender, EventArgs e)
        {
            Input.MouseState = Mouse.GetState();
            _isActive = true;
        }

        private void IsDeactivated(object sender, EventArgs e)
        {
            _isActive = false;
        }

        /// <summary>
        /// Update rendertargets and backbuffer when resizing window size
        /// </summary>
        private void ClientChangedWindowSize(object sender, EventArgs e)
        {
            if (GraphicsDevice.Viewport.Width != oldSize.X ||
                GraphicsDevice.Viewport.Height != oldSize.Y)
            {
                if (Window.ClientBounds.Width == 0) return;
                _graphics.PreferredBackBufferWidth = Window.ClientBounds.Width;
                _graphics.PreferredBackBufferHeight = Window.ClientBounds.Height;

                _graphics.ApplyChanges();

                ViewerSettings.g_ScreenWidth = Window.ClientBounds.Width;
                ViewerSettings.g_ScreenHeight = Window.ClientBounds.Height;

                _screenManager.UpdateProjection();
                GuiLogicSample.Instance.UpdateResolution();

                oldSize.X = _graphics.PreferredBackBufferWidth;
                oldSize.Y = _graphics.PreferredBackBufferHeight;
            }
        }
        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            _screenManager.Load(Content, GraphicsDevice);
            _screenManager.Initialize(GraphicsDevice);
            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {

        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {

        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            // TODO: Add your update logic here


            _screenManager.Update(gameTime, _isActive);

            if (!_isActive) return;

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                Input.WasKeyPressed(Keys.Escape))
            {
                UnloadContent();
                Exit();
            }

            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            if (!_isActive) return;

            GraphicsDevice.Clear(ViewerSettings.bgColor);
            _screenManager.Draw(gameTime);



            base.Draw(gameTime);
        }
    }
}
