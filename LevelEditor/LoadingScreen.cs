using LevelEditor.XnaUi;
using LevelEditor.XnaUi.Controls;
using LevelEditor.XnaUi.Generic;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditor
{
    public class LoadingScreen : XNAWindow
    {
        public LoadingScreen(WindowManager windowManager) : base(windowManager)
        {

        }

        private static readonly object locker = new object();

        private bool visibleSpriteCursor = false;

        private Task updaterInitTask = null;
        private Task mapLoadTask = null;

        public override void Initialize()
        {
            ClientRectangle = new Rectangle(0, 0, 800, 600);
            Name = "LoadingScreen";

            BackgroundTexture = AssetLoader.LoadTexture("loadingscreen.png");

            base.Initialize();

            CenterOnParent();
            //mapLoadTask = new Task(LoadMaps);
            //mapLoadTask.Start();

            if (this.Cursor.Visible)
            {
                this.Cursor.Visible = false;
                visibleSpriteCursor = true;
            }
        }

        private void Finish()
        {
            var topBar = new TopBar(WindowManager);

            var mainMenu = new MainMenu(WindowManager, topBar);
            WindowManager.AddAndInitializeControl(mainMenu);
            WindowManager.RemoveControl(this);

            this.Cursor.Visible = visibleSpriteCursor;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (updaterInitTask == null || updaterInitTask.Status == TaskStatus.RanToCompletion)
            {
                if (mapLoadTask.Status == TaskStatus.RanToCompletion)
                    Finish();
            }
        }

        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);
        }
    }
}
