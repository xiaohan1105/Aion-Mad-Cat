using Common.Collections;
using GeoLevelEditorCore.Logic;
using GeoLevelEditorCore.Render;
using GeoLevelEditorCore.Util;
using MathCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NavEngineCore.NavMesh;
using System.Collections.Generic;

namespace GeoLevelEditorCore.Component
{
    public class DrawNavMeshComponent
    {
        public NavMeshLoader NavMeshLoader;
        public Camera Camera { get; set; }

        public List<VertexBuffer> VertexBuffers;

        private GraphicsDevice graphicsDevice;

        public DrawNavMeshComponent(GraphicsDevice graphicsDevice, Camera camera, NavMeshLoader navMeshLoader)
        {
            this.graphicsDevice = graphicsDevice;
            Camera = camera;
            NavMeshLoader = navMeshLoader;
            VertexBuffers = new List<VertexBuffer>();
            Initialize();
        }

        public void Initialize()
        {
            NativeList<Vector3F> points = new NativeList<Vector3F>(2);
            NativeList<int> indices = new NativeList<int>(2);
            NavMeshLoader.GetTileGeometry(points, indices);
            var vertices = new VertexPositionColorNormal[indices.Length];

            for (int i = 0; i < indices.Length; i += 3)
            {
                var p1 = points[indices[i]];
                var p2 = points[indices[i + 1]];
                var p3 = points[indices[i + 2]];

                var pp1 = new Vector3(p1.X, -p1.Z, p1.Y);
                var pp2 = new Vector3(p2.X, -p2.Z, p2.Y);
                var pp3 = new Vector3(p3.X, -p3.Z, p3.Y);

                var normal = MathUtil.CalculateNormal(pp1, pp3, pp2);
                vertices[i] = new VertexPositionColorNormal(pp2, new Color(Color.Purple, 80f), normal);
                vertices[i + 1] = new VertexPositionColorNormal(pp1, new Color(Color.Purple, 80f), normal);
                vertices[i + 2] = new VertexPositionColorNormal(pp3, new Color(Color.Purple, 80f), normal);
            }

            points.Dispose();
            indices.Dispose();
            VertexBuffers = new List<VertexBuffer>(VertexBufferUtil.CreateLargeVertexBuffer(graphicsDevice, vertices));
        }
        public void Draw(BasicEffect effect)
        {
            foreach (var vb in VertexBuffers)
            {
                graphicsDevice.SetVertexBuffer(vb);
                foreach (EffectPass pass in effect.CurrentTechnique.Passes)
                {
                    pass.Apply();
                    graphicsDevice.DrawPrimitives(PrimitiveType.TriangleList, 0, vb.VertexCount / 3);
                }
            }
        }
    }
}
