using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GeoLevelEditorCore.Render
{
    // http://www.riemers.net/eng/Tutorials/XNA/Csharp/Series1/Terrain_lighting.php
    public struct VertexPositionColorNormal : IVertexType
    {
        public Vector3 Position;
        public Color Color;
        public Vector3 Normal;

        public readonly static VertexDeclaration VertexDeclaration = new VertexDeclaration(
            new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0),
            new VertexElement(sizeof(float) * 3, VertexElementFormat.Color, VertexElementUsage.Color, 0),
            new VertexElement(sizeof(float) * 3 + 4, VertexElementFormat.Vector3, VertexElementUsage.Normal, 0));

        public VertexPositionColorNormal(Vector3 pos, Color color, Vector3 normal)
        {
            Position = pos;
            Color = color;
            Normal = normal;
        }

        VertexDeclaration IVertexType.VertexDeclaration
        {
            get { return VertexDeclaration; }
        }
    }
}
