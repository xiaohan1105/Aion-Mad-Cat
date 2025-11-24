using GeoEngineCore.Models.Geometry;
using GeoLevelEditorCore.Logic;
using GeoLevelEditorCore.Render;
using GeoLevelEditorCore.Static;
using GeoLevelEditorCore.Util;
using MathCore.Geometry3D;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using System.Collections.Generic;

namespace GeoLevelEditorCore.Component
{
    public class DrawTerrainComponent
    {
        public Camera Camera { get; set; }
        public Terrain Terrain { get; set; }

        private BasicEffect basicEffect;

        private GraphicsDevice graphicsDevice;

        private VertexPositionColorNormal[] terrainVertices;

        public DrawTerrainComponent(GraphicsDevice graphicsDevice, Camera camera, Terrain terrain)
        {
            this.graphicsDevice = graphicsDevice;
            Camera = camera;
            Terrain = terrain;
            basicEffect = new BasicEffect(graphicsDevice);
            Initialize();
        }

        public void Initialize()
        {
            int width = ViewerStats.GeoMap.WorldSize / 2;
            List<VertexPositionColorNormal> points = new List<VertexPositionColorNormal>();
            int tableSize = ViewerStats.GeoMap.WorldSize;
            terrainVertices = new VertexPositionColorNormal[width * width * 3 * 2];
            int dst = 0;


            var pp = new Vector3();
            for (int y = 0; y < width; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    pp = new Vector3(x * 2, y * 2, ViewerStats.GeoMap.Terrain.VertexLookup(x, y).Z);
                    points.Add(new VertexPositionColorNormal(pp, Color.Green, Vector3.One));
                }
            }
            //defining triangles
            int ind1 = 0;
            int ind2 = 0;
            int xLenght = width;
            var p1 = new Vector3();
            var p2 = new Vector3();
            var p3 = new Vector3();
            var p4 = new Vector3();
            for (var y = 0; y < width - 1; y++)
            {
                for (var x = 0; x < width - 1; x++)
                {
                    ind1 = x + y * xLenght;
                    ind2 = ind1 + xLenght;

                    //first triangle
                    p1 = points[ind1].Position;
                    p2 = points[ind1 + 1].Position;
                    p3 = points[ind2].Position;
                    p4 = points[ind2 + 1].Position;

                    Color color;
                    if (Math.Abs(p1.Z - p2.Z) >= 2 || Math.Abs(p1.Z - p3.Z) >= 2)
                        color = Color.White;
                    else
                        color = Color.Green;
                    //////Good nav gen
                    //var normal1 = MathUtil.CalculateNormal(p1, p4, p3);
                    //terrainVertices[dst++] = new VertexPositionColorNormal(p1, color, normal1);
                    //terrainVertices[dst++] = new VertexPositionColorNormal(p4, color, normal1);
                    //terrainVertices[dst++] = new VertexPositionColorNormal(p3, color, normal1);

                    //// Tri 2/2
                    //var normal2 = MathUtil.CalculateNormal(p2, p4, p1);
                    //terrainVertices[dst++] = new VertexPositionColorNormal(p1, color, normal2);
                    //terrainVertices[dst++] = new VertexPositionColorNormal(p2, color, normal2);
                    //terrainVertices[dst++] = new VertexPositionColorNormal(p4, color, normal2);


                    ////Good Visual
                    var normal1 = MathUtil.CalculateNormal(p1, p3, p2);
                    terrainVertices[dst++] = new VertexPositionColorNormal(p1, color, normal1);
                    terrainVertices[dst++] = new VertexPositionColorNormal(p3, color, normal1);
                    terrainVertices[dst++] = new VertexPositionColorNormal(p2, color, normal1);

                    // Tri 2/2
                    var normal2 = MathUtil.CalculateNormal(p3, p4, p2);
                    terrainVertices[dst++] = new VertexPositionColorNormal(p2, color, normal2);
                    terrainVertices[dst++] = new VertexPositionColorNormal(p3, color, normal2);
                    terrainVertices[dst++] = new VertexPositionColorNormal(p4, color, normal2);
                }
            }
        }
        public void Draw(BasicEffect effect)
        {
            //basicEffect.CurrentTechnique = basicEffect.Techniques["BasicEffect_VertexLighting_VertexColor_NoFog"];
            //basicEffect.Parameters["WorldViewProj"].SetValue(Matrix.Identity * Camera.Projection * Camera.ViewFix);
            basicEffect.EnableDefaultLighting();
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                using (VertexBuffer buffer = new VertexBuffer(graphicsDevice, VertexPositionNormalTexture.VertexDeclaration, terrainVertices.Length, BufferUsage.WriteOnly))
                {
                    // Load the buffer
                    buffer.SetData(terrainVertices);

                    // Send the vertex buffer to the device
                    graphicsDevice.SetVertexBuffer(buffer);

                }

                // Draw the primitives from the vertex buffer to the device as triangles
                graphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, terrainVertices, 0, terrainVertices.Length / 3);
            }
            basicEffect.LightingEnabled = false;
        }
        public List<VertexPositionColorNormal> GetSelectedVertices() => terrainVertices.Where(v => v.Color == Color.Red).ToList();
        public List<VertexPositionColorNormal> GetVertices() => terrainVertices.ToList();
        public void AddSelectedTriangle(Triangle3F triangle, bool unselected = false)
        {
            var x = (int)triangle.Point0.X / 2;
            var y = (int)triangle.Point0.Y / 2;

            int[] vertexes = new int[3];

            if (x < 0 || y < 0) return;

            vertexes[0] = (x * 6) + (y * (Terrain.Width - 1) * 6);//p1
            vertexes[1] = (x * 6 + 1) + (y * (Terrain.Width - 1) * 6);//p2
            vertexes[2] = (x * 6 + 2) + (y * (Terrain.Width - 1) * 6);//p3

            if (vertexes[0] > terrainVertices.Length) return;

            var p1 = terrainVertices[vertexes[0]].Position;//p1
            var p2 = terrainVertices[vertexes[1]].Position;//p2
            var p3 = terrainVertices[vertexes[2]].Position;//p3

            if (triangle.Point0.X != p1.X || triangle.Point0.Y != p1.Y || triangle.Point0.Z != p1.Z ||
                triangle.Point1.X != p3.X || triangle.Point1.Y != p3.Y || triangle.Point1.Z != p3.Z ||
                triangle.Point2.X != p2.X || triangle.Point2.Y != p2.Y || triangle.Point2.Z != p2.Z)
            {// Tri 2/2
                x = (int)triangle.Point1.X / 2;
                y = (int)triangle.Point1.Y / 2;

                if (x < 0 || y < 0) return;

                vertexes[0] = (x * 6 - 1) + (y * (Terrain.Width - 1) * 6);//p1
                vertexes[1] = (x * 6 - 2) + (y * (Terrain.Width - 1) * 6);//p2
                vertexes[2] = (x * 6 - 3) + (y * (Terrain.Width - 1) * 6);//p3
            }

            Color color = unselected ? Color.Green : Color.Red;
            if (vertexes[0] < 0 || vertexes[1] < 0 || vertexes[2] < 0) return;
            terrainVertices[vertexes[0]].Color = color;
            terrainVertices[vertexes[1]].Color = color;
            terrainVertices[vertexes[2]].Color = color;
        }
    }
}
