using GeoLevelEditorCore.Logic;
using GeoLevelEditorCore.Models;
using GeoLevelEditorCore.Render;
using GeoLevelEditorCore.Util;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace GeoLevelEditorCore.Component
{
    public class DrawZoneComponent
    {
        public ZoneInfo ZoneInfo;
        public Camera Camera { get; set; }

        public List<VertexBuffer> VertexBuffers;

        private GraphicsDevice graphicsDevice;

        public DrawZoneComponent(GraphicsDevice graphicsDevice, Camera camera, ZoneInfo zoneInfo)
        {
            this.graphicsDevice = graphicsDevice;
            Camera = camera;
            ZoneInfo = zoneInfo;
            VertexBuffers = new List<VertexBuffer>();
            Initialize();
        }

        public void Initialize()
        {
            var vertices = new VertexPositionColorNormal[(ZoneInfo.ZonePointsInfo.Points.PointsData.Length + 1) * 3 * 2];
            int h = 0;
            for (int i = 0; i < ZoneInfo.ZonePointsInfo.Points.PointsData.Length; i++)
            {
                var p1 = new Vector3(ZoneInfo.ZonePointsInfo.Points.PointsData[i], ZoneInfo.ZonePointsInfo.Bottom);
                var p2 = new Vector3(ZoneInfo.ZonePointsInfo.Points.PointsData[i], ZoneInfo.ZonePointsInfo.Top);

                Vector3 p3, p4;
                if(i == ZoneInfo.ZonePointsInfo.Points.PointsData.Length - 1)
                {
                    p3 = new Vector3(ZoneInfo.ZonePointsInfo.Points.PointsData[0], ZoneInfo.ZonePointsInfo.Bottom);
                    p4 = new Vector3(ZoneInfo.ZonePointsInfo.Points.PointsData[0], ZoneInfo.ZonePointsInfo.Top);
                }
                else
                {
                    p3 = new Vector3(ZoneInfo.ZonePointsInfo.Points.PointsData[i + 1], ZoneInfo.ZonePointsInfo.Bottom);
                    p4 = new Vector3(ZoneInfo.ZonePointsInfo.Points.PointsData[i + 1], ZoneInfo.ZonePointsInfo.Top);
                }


                var normal1 = MathUtil.CalculateNormal(p1, p2, p3);
                vertices[h++] = new VertexPositionColorNormal(p1, new Color(Color.Black, 80f), normal1);
                vertices[h++] = new VertexPositionColorNormal(p2, new Color(Color.Black, 80f), normal1);
                vertices[h++] = new VertexPositionColorNormal(p3, new Color(Color.Black, 80f), normal1);

                var normal2 = MathUtil.CalculateNormal(p2, p4, p3);
                vertices[h++] = new VertexPositionColorNormal(p3, new Color(Color.Black, 80f), normal2);
                vertices[h++] = new VertexPositionColorNormal(p2, new Color(Color.Black, 80f), normal2);
                vertices[h++] = new VertexPositionColorNormal(p4, new Color(Color.Black, 80f), normal2);
            }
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
