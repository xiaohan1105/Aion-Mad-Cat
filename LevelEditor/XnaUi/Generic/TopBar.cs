using LevelEditor.XnaUi.Controls;
using LevelEditor.XnaUi.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace LevelEditor.XnaUi.Generic
{
    /// <summary>
    /// A top bar that allows switching between various client windows.
    /// </summary>
    public class TopBar : XNAPanel
    {
        /// <summary>
        /// The number of seconds that the top bar will stay down after it has
        /// lost input focus.
        /// </summary>
        const double DOWN_TIME_WAIT_SECONDS = 1.0;
        const double EVENT_DOWN_TIME_WAIT_SECONDS = 2.0;
        const double STARTUP_DOWN_TIME_WAIT_SECONDS = 3.5;

        const double DOWN_MOVEMENT_RATE = 1.7;
        const double UP_MOVEMENT_RATE = 1.7;
        const int APPEAR_CURSOR_THRESHOLD_Y = 8;

        private const string DEFAULT_PM_BTN_LABEL = "Private Messages (F4)";

        public TopBar(
            WindowManager windowManager
        ) : base(windowManager)
        {
            downTimeWaitTime = TimeSpan.FromSeconds(DOWN_TIME_WAIT_SECONDS);
        }

        public SwitchType LastSwitchType { get; private set; }
        private XNALabel lblTime;
        private XNALabel lblDate;
        private XNALabel lblCnCNetStatus;
        private XNALabel lblCnCNetPlayerCount;
        private XNALabel lblConnectionStatus;

        private XNAButton btnMainButton;
        private XNAButton btnCnCNetLobby;
        private XNAButton btnPrivateMessages;
        private XNAButton btnOptions;
        private XNAButton btnLogout;

        private CancellationTokenSource cncnetPlayerCountCancellationSource;
        private static readonly object locker = new object();

        private TimeSpan downTime = TimeSpan.FromSeconds(DOWN_TIME_WAIT_SECONDS - STARTUP_DOWN_TIME_WAIT_SECONDS);

        private TimeSpan downTimeWaitTime;

        private bool isDown = true;

        private double locationY = -40.0;


        public void Clean()
        {
            if (cncnetPlayerCountCancellationSource != null)
                cncnetPlayerCountCancellationSource.Cancel();
        }

        public override void Initialize()
        {
            Name = "TopBar";
            ClientRectangle = new Rectangle(0, -39, WindowManager.RenderResolutionX, 39);
            PanelBackgroundDrawMode = PanelBackgroundImageDrawMode.STRETCHED;
            BackgroundTexture = AssetLoader.CreateTexture(Color.Black, 1, 1);
            DrawBorders = false;

            btnMainButton = new XNAButton(WindowManager);
            btnMainButton.Name = "btnMainButton";
            btnMainButton.ClientRectangle = new Rectangle(12, 9, 160, 50);
            btnMainButton.Text = "Main Menu (F2)";

            btnCnCNetLobby = new XNAButton(WindowManager);
            btnCnCNetLobby.Name = "btnCnCNetLobby";
            btnCnCNetLobby.ClientRectangle = new Rectangle(184, 9, 160, 50);
            btnCnCNetLobby.Text = "CnCNet Lobby (F3)";

            btnPrivateMessages = new XNAButton(WindowManager);
            btnPrivateMessages.Name = "btnPrivateMessages";
            btnPrivateMessages.ClientRectangle = new Rectangle(356, 9, 160, 50);
            btnPrivateMessages.Text = DEFAULT_PM_BTN_LABEL;

            lblDate = new XNALabel(WindowManager);
            lblDate.Name = "lblDate";
            lblDate.FontIndex = 1;
            lblDate.Text = Renderer.GetSafeString(DateTime.Now.ToShortDateString(), lblDate.FontIndex);
            lblDate.ClientRectangle = new Rectangle(Width -
                (int)Renderer.GetTextDimensions(lblDate.Text, lblDate.FontIndex).X - 12, 18,
                lblDate.Width, lblDate.Height);

            lblTime = new XNALabel(WindowManager);
            lblTime.Name = "lblTime";
            lblTime.FontIndex = 1;
            lblTime.Text = "99:99:99";
            lblTime.ClientRectangle = new Rectangle(Width -
                (int)Renderer.GetTextDimensions(lblTime.Text, lblTime.FontIndex).X - 12, 4,
                lblTime.Width, lblTime.Height);



            lblConnectionStatus = new XNALabel(WindowManager);
            lblConnectionStatus.Name = "lblConnectionStatus";
            lblConnectionStatus.FontIndex = 1;
            lblConnectionStatus.Text = "OFFLINE";

            AddChild(lblTime);
            AddChild(lblDate);
            AddChild(btnMainButton);
            AddChild(btnCnCNetLobby);
            AddChild(btnPrivateMessages);
            AddChild(lblConnectionStatus);



            lblConnectionStatus.CenterOnParent();

            base.Initialize();

            Keyboard.OnKeyPressed += Keyboard_OnKeyPressed;

        }




        private void ConnectionEvent(string text)
        {
            lblConnectionStatus.Text = text;
            lblConnectionStatus.CenterOnParent();
            isDown = true;
            downTime = TimeSpan.FromSeconds(DOWN_TIME_WAIT_SECONDS - EVENT_DOWN_TIME_WAIT_SECONDS);
        }



        private void Keyboard_OnKeyPressed(object sender, KeyPressEventArgs e)
        {
            if (!Enabled || !WindowManager.HasFocus)
                return;

            switch (e.PressedKey)
            {
                case Keys.F1:
                    BringDown();
                    break;
                    //case Keys.F2 when btnMainButton.AllowClick:
                    //    BtnMainButton_LeftClick(this, EventArgs.Empty);
                    //    break;
                    //case Keys.F3 when btnCnCNetLobby.AllowClick:
                    //    BtnCnCNetLobby_LeftClick(this, EventArgs.Empty);
                    //    break;
                    //case Keys.F4 when btnPrivateMessages.AllowClick:
                    //    BtnPrivateMessages_LeftClick(this, EventArgs.Empty);
                    //    break;
                    //case Keys.F12 when btnOptions.AllowClick:
                    //    BtnOptions_LeftClick(this, EventArgs.Empty);
                    //    break;
            }
        }

        public override void OnMouseOnControl()
        {
            if (Cursor.Location.Y > -1)
                BringDown();

            base.OnMouseOnControl();
        }

        void BringDown()
        {
            isDown = true;
            downTime = TimeSpan.Zero;
        }



        public override void Update(GameTime gameTime)
        {
            if (Cursor.Location.Y < APPEAR_CURSOR_THRESHOLD_Y && Cursor.Location.Y > -1)
                BringDown();

            if (isDown)
            {
                if (locationY < 0)
                {
                    locationY += DOWN_MOVEMENT_RATE * (gameTime.ElapsedGameTime.TotalMilliseconds / 10.0);
                    ClientRectangle = new Rectangle(X, (int)locationY,
                        Width, Height);
                }

                downTime += gameTime.ElapsedGameTime;

                isDown = downTime < downTimeWaitTime;
            }
            else
            {
                if (locationY > -Height - 1)
                {
                    locationY -= UP_MOVEMENT_RATE * (gameTime.ElapsedGameTime.TotalMilliseconds / 10.0);
                    ClientRectangle = new Rectangle(X, (int)locationY,
                        Width, Height);
                }
                else
                    return; // Don't handle input when the cursor is above our game window
            }

            DateTime dtn = DateTime.Now;

            lblTime.Text = Renderer.GetSafeString(dtn.ToLongTimeString(), lblTime.FontIndex);
            string dateText = Renderer.GetSafeString(dtn.ToShortDateString(), lblDate.FontIndex);
            if (lblDate.Text != dateText)
                lblDate.Text = dateText;

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            Renderer.DrawRectangle(new Rectangle(X, ClientRectangle.Bottom - 2, Width, 1), UISettings.ActiveSettings.PanelBorderColor);
        }
    }

    public enum SwitchType
    {
        PRIMARY,
        SECONDARY
    }
}
