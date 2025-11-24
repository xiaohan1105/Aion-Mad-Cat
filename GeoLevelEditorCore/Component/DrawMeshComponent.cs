using GeoLevelEditorCore.Logic;
using GeoLevelEditorCore.Models;
using GeoLevelEditorCore.Models.Enums;
using GeoLevelEditorCore.Render;
using GeoLevelEditorCore.Static;
using MathCore;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace GeoLevelEditorCore.Component
{
    public class DrawMeshComponent
    {
        public GeoBBNode Node { get; protected set; }
        public Camera Camera { get; set; }

        public List<VertexBuffer> VertexBuffers;

        private GraphicsDevice graphicsDevice;

        private VertexPositionColorNormal[] vertices;
        public DrawMeshComponent(GraphicsDevice graphicsDevice, Camera camera, GeoBBNode node)
        {
            this.graphicsDevice = graphicsDevice;
            Camera = camera;
            Node = node;
            VertexBuffers = new List<VertexBuffer>();
            Initialize();
        }

        public void Initialize()
        {
            vertices = new VertexPositionColorNormal[Node.GeometryMesh.Mesh.Faces.Length * 3];
            int i = 0, n = 0;
            foreach (var face in Node.GeometryMesh.Mesh.Faces)
            {
                var v0 = Node.Transformer.Transform(Node.GeometryMesh.Mesh.Vertexes[face.V0].Position);
                var v1 = Node.Transformer.Transform(Node.GeometryMesh.Mesh.Vertexes[face.V1].Position);
                var v2 = Node.Transformer.Transform(Node.GeometryMesh.Mesh.Vertexes[face.V2].Position);

                var vn0 = Node.GeometryMesh.Mesh.Vertexes[face.V0].Normal;
                var vn1 = Node.GeometryMesh.Mesh.Vertexes[face.V1].Normal;
                var vn2 = Node.GeometryMesh.Mesh.Vertexes[face.V2].Normal;

                var p0 = new Vector3(v0.X, v0.Y, v0.Z);
                var p1 = new Vector3(v1.X, v1.Y, v1.Z);
                var p2 = new Vector3(v2.X, v2.Y, v2.Z);

                var n0 = new Vector3(vn0.X, vn0.Y, vn0.Z);
                var n1 = new Vector3(vn1.X, vn1.Y, vn1.Z);
                var n2 = new Vector3(vn2.X, vn2.Y, vn2.Z);

                vertices[i++] = new VertexPositionColorNormal(p1, GetColor(Node.Intentions), n1);
                vertices[i++] = new VertexPositionColorNormal(p0, GetColor(Node.Intentions), n0);
                vertices[i++] = new VertexPositionColorNormal(p2, GetColor(Node.Intentions), n2);
            }
        }        

        public void Draw(BasicEffect effect)
        {
            if ((Node.NodeAction & NodeAction.NodeDelete) == NodeAction.NodeDelete)
            {
                if (ViewerSettings.ShowDeleted)
                    effect.EmissiveColor = new Vector3(0, 1, 0);
                else return;
            }
            if ((Node.NodeAction & NodeAction.MeshDelete) == NodeAction.MeshDelete)
            {
                if (ViewerSettings.ShowDeleted)
                    effect.EmissiveColor = new Vector3(0, 0, 1);
                else return;
            }
            if (Node.HasModifyColl) UpdateCollisonColor();

            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, vertices, 0, vertices.Length / 3);
            }
            effect.EmissiveColor = new Vector3(0, 0, 0);
        }
        public void SetSelected()
        {
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i].Color = Color.Chocolate;
            }
        }
        public void UnsetSelected()
        {
            UpdateCollisonColor();
        }
        public void UpdateCollisonColor()
        {
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i].Color = GetColor(Node.Intentions);
            }
        }

        private Color GetColor(CollisionIntention collisionIntention)
        {
            Color color = Color.Orange;
            if ((CollisionIntention.Movable & collisionIntention) == CollisionIntention.Movable)
            {
                color = Color.Blue;
            }
            else if ((CollisionIntention.Event & collisionIntention) == CollisionIntention.Event)
            {
                color = Color.Pink;
            }
            else if ((CollisionIntention.Door & collisionIntention) == CollisionIntention.Door)
            {
                color = Color.Magenta;
            }
            else if ((CollisionIntention.Walk & collisionIntention) == CollisionIntention.Walk)
            {
                color = Color.Aqua;
            }
            else if ((CollisionIntention.Skill & collisionIntention) == CollisionIntention.Skill)
            {
                color = Color.Yellow;
            }
            else if ((CollisionIntention.Material & collisionIntention) == CollisionIntention.Material)
            {
                color = Color.Olive;
            }
            else if ((CollisionIntention.Physical & collisionIntention) == CollisionIntention.Physical)
            {
                color = Color.OrangeRed;
            }
            return color;
        }
    }
}
