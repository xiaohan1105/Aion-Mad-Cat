using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using GeoLevelEditorCore.Logic;
using GeoLevelEditorCore.Static;

namespace GeoLevelEditorCore.Render
{
    public class Renderer
    {
        private GraphicsDevice _graphics;
        private SpriteBatch _spriteBatch;
        private BasicEffect basicEffect;

        public void Initialize(GraphicsDevice graphicsDevice)
        {
            _graphics = graphicsDevice;
            _spriteBatch = new SpriteBatch(graphicsDevice);
            basicEffect = new BasicEffect(graphicsDevice);
        }

        public void Draw(Camera camera, MainLogic mainLogic, GameTime gameTime)
        {
            _graphics.DepthStencilState = DepthStencilState.Default;

            basicEffect.View = camera.View;
            basicEffect.Projection = camera.Projection;
            if (ViewerSettings.fogEnabled)
            {
                basicEffect.FogEnabled = ViewerSettings.fogEnabled;
                basicEffect.FogStart = ViewerSettings.fogStart;
                basicEffect.FogEnd = ViewerSettings.fogEnd;
                basicEffect.FogColor = ViewerSettings.fogColor;
            }
            basicEffect.VertexColorEnabled = true;
            mainLogic.Draw(basicEffect);
        }
    }
}
