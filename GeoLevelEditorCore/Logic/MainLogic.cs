using GeoLevelEditorCore.Component;
using GeoLevelEditorCore.GUI.Helper;
using GeoLevelEditorCore.HelperSuiteExtension.GUIHelper;
using GeoLevelEditorCore.Models;
using GeoLevelEditorCore.Models.Enums;
using GeoLevelEditorCore.Static;
using MathCore;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using MathCore.Geometry3D.Bounding;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using GuiTextBlockLoadDialog = GeoLevelEditorCore.HelperSuiteExtension.GUI.GuiTextBlockLoadDialog;
using Keys = Microsoft.Xna.Framework.Input.Keys;

namespace GeoLevelEditorCore.Logic
{
    public class MainLogic
    {
        DrawMeshComponent[] meshComponents = null;
        DrawZoneComponent[] zoneComponents = null;
        DrawTerrainComponent terrainComponent = null;
        DrawNavMeshComponent navMeshComponent = null;
        VertexPositionColor[] points;
        VertexPositionColor[] collides;
        VertexPositionColor[] ray;
        Vector3F contact = Vector3F.Zero;
        bool _disableDraw = false;
        bool _isEntitySelected => ViewerStats.SelectedNode != null;
        bool m_pressControl = false;
        bool m_pressShift = false;
        public Texture2D loadedTexture;
        public GuiTextBlockLoadDialog modelLoader;
        public DrawTerrainComponent TerrainComponent => terrainComponent;

        private GraphicsDevice GraphicsDevice;
        private Camera camera;
        public void Initialize(GraphicsDevice graphicsDevice)
        {
            this.GraphicsDevice = graphicsDevice;

            camera = new Camera(new Vector3(0, 500, 500), 180f, 50f);

            GUIContentLoaderModelViewer.LoadedDelegate += LoadingWorldMap;
            TaskManager.GeneratedNavmeshDelegate += LoadingNavMesh;
        }
        public void LoadingWorldMap()
        {
            if (ViewerStats.GeoMap != null)
            {
                _disableDraw = true;
                if(meshComponents != null)
                {
                    meshComponents = null;
                    terrainComponent = null;
                    navMeshComponent = null;
                    zoneComponents = null;
                }
                meshComponents = new DrawMeshComponent[ViewerStats.GeoMap.GeoBBTree.IdGen];
                ViewerStats.GeoMap.GeoBBTree.TraverseMesh((node) =>
                {
                    meshComponents[node.Id - 1] = new DrawMeshComponent(GraphicsDevice, camera, node);
                });
                terrainComponent = new DrawTerrainComponent(GraphicsDevice, camera, ViewerStats.GeoMap.Terrain);
                GC.Collect();
                if (ViewerStats.MapZones != null)
                {
                    zoneComponents = new DrawZoneComponent[ViewerStats.MapZones.SubZones.Zones.Count];
                    int i = 0;
                    foreach (var zone in ViewerStats.MapZones.SubZones.Zones)
                    {
                        zone.PointsInfo.PostDeserialize();
                        zoneComponents[i++] = new DrawZoneComponent(GraphicsDevice, camera, zone);
                    }
                }
                if(ViewerStats.NavMeshLoader != null)
                {
                    navMeshComponent = new DrawNavMeshComponent(GraphicsDevice, camera, ViewerStats.NavMeshLoader);
                }
                _disableDraw = false;
            }
        }

        void LoadingNavMesh()
        {
            //terrainComponent?.Initialize();
            _disableDraw = true;
            if (ViewerStats.NavMeshLoader != null && ViewerStats.NavMeshLoader.Tiles.Count > 0)
            {
                navMeshComponent = new DrawNavMeshComponent(GraphicsDevice, camera, ViewerStats.NavMeshLoader);
            }
            _disableDraw = false;
        }

        bool s_mouseDown = false;
        int s_mouseStartX = 0, s_mouseStartY = 0;
        KeyStateWatcher s_ksw1 = new KeyStateWatcher(Keys.D1);
        KeyStateWatcher s_ksw2 = new KeyStateWatcher(Keys.D2);
        KeyStateWatcher s_ksw3 = new KeyStateWatcher(Keys.D3);
        KeyStateWatcher s_ksw4 = new KeyStateWatcher(Keys.Delete);
        KeyStateWatcher s_ksw5 = new KeyStateWatcher(Keys.Insert);
        KeyStateWatcher s_ksw6 = new KeyStateWatcher(Keys.D6);
        KeyStateWatcher s_ksw7 = new KeyStateWatcher(Keys.D7);

        private bool s_wasPreviouslyActive;
        private void InputEvents()
        {
            if (!ViewerStats.LevelViewer.IsActive) return;
            var kb = Keyboard.GetState();
            List<VertexPositionColor> vertices = new List<VertexPositionColor>();
            float speedMult = 0.01f;
            if (kb.IsKeyDown(Keys.LeftShift) || kb.IsKeyDown(Keys.RightShift))
                speedMult = 0.4f;

            if (kb.IsKeyDown(Keys.W))
            {
                camera.Forward(speedMult);
            }
            if (kb.IsKeyDown(Keys.S))
            {
                camera.Backward(speedMult);
            }
            if (kb.IsKeyDown(Keys.A))
            {
                camera.Left(speedMult);
            }
            if (kb.IsKeyDown(Keys.D))
            {
                camera.Right(speedMult);
            }
            if (kb.IsKeyDown(Keys.Q))
            {
                camera.Turn(-2f);
            }
            if (kb.IsKeyDown(Keys.E))
            {
                camera.Turn(2f);
            }
            if (kb.IsKeyDown(Keys.R))
            {
                camera.MoveUp(speedMult);
            }
            if (kb.IsKeyDown(Keys.F))
            {
                camera.MoveDown(speedMult);
            }
            if (kb.IsKeyDown(Keys.LeftControl))
            {
                m_pressControl = true;
            }
            if (kb.IsKeyUp(Keys.LeftControl))
            {
                m_pressControl = false;
            }
            if (kb.IsKeyDown(Keys.LeftShift))
            {
                m_pressShift = true;
            }
            if (kb.IsKeyUp(Keys.LeftShift))
            {
                m_pressShift = false;
            }

            if (kb.IsKeyDown(Keys.Z))
            {
                if (contact != Vector3F.Zero)
                {
                    Vector3F pos = new Vector3F(contact.X, contact.Y, contact.Z + 2f);
                    Vector3F dir = new Vector3F(contact.X, contact.Y, contact.Z - 30f);

                    Ray3F rayL = new Ray3F(dir, pos, (dir - pos).Length);

                    vertices.Add(new VertexPositionColor(new Vector3(pos.X, pos.Y, pos.Z), Color.Black));
                    vertices.Add(new VertexPositionColor(new Vector3(dir.X, dir.Y, dir.Z), Color.Black));

                    ray = vertices.ToArray();

                    vertices.Clear();

                    CollisionResults results = new CollisionResults(CollisionIntention.All);

                    ViewerStats.GeoMap?.CollideWith(rayL, ref results);

                    foreach (var result in results.Results)
                    {
                        Debug.WriteLine($"result: {result.GeometryMesh.ParentModel.Name} contact: {result.ContactPoint}");
                    }
                }
            }
            // toggles
            if (s_ksw1.IsDown(ref kb))
                ViewerSettings.ShowTerrain ^= true;
            if (s_ksw2.IsDown(ref kb))
                ViewerSettings.ShowMesh ^= true;
            if (s_ksw3.IsDown(ref kb))
                ViewerSettings.ShowNames ^= true;

            if (kb.IsKeyDown(Keys.Delete) && _isEntitySelected)
            {
                if (kb.IsKeyDown(Keys.LeftShift) || kb.IsKeyDown(Keys.RightShift))
                {
                    ViewerStats.SelectedNode.NodeAction |= NodeAction.MeshDelete;
                    ViewerStats.GeoMap.GeoBBTree.TraverseMesh((node) =>
                    {
                        if (node.GeometryMesh.ParentModel.Name == ViewerStats.SelectedNode.GeometryMesh.ParentModel.Name)
                        {
                            node.NodeAction |= NodeAction.MeshDelete;
                        }
                    });
                }
                else if (kb.IsKeyDown(Keys.LeftControl) || kb.IsKeyDown(Keys.RightControl))
                {
                    ViewerStats.GeoMap.GeoBBTree.TraverseMesh((node) =>
                    {
                        if (node.GeometryMesh.ParentModel.Name == ViewerStats.SelectedNode.GeometryMesh.ParentModel.Name)
                        {
                            node.NodeAction |= NodeAction.NodeDelete;
                        }
                    });
                }
                else
                {
                    ViewerStats.SelectedNode.NodeAction |= NodeAction.NodeDelete;
                }
                ViewerStats.SelectedMeshComponent.UnsetSelected();
                ViewerStats.SelectedMeshComponent = null;
            }
            if (kb.IsKeyDown(Keys.Insert) && _isEntitySelected)
            {
                if (kb.IsKeyDown(Keys.LeftShift) || kb.IsKeyDown(Keys.RightShift))
                {
                    ViewerStats.GeoMap.GeoBBTree.TraverseMesh((node) =>
                    {
                        if (node.GeometryMesh.ParentModel.Name == ViewerStats.SelectedNode.GeometryMesh.ParentModel.Name && (node.NodeAction & NodeAction.MeshDelete) == NodeAction.MeshDelete)
                        {
                            node.NodeAction ^= NodeAction.MeshDelete;
                        }
                    });
                }
                else if (kb.IsKeyDown(Keys.LeftControl) || kb.IsKeyDown(Keys.RightControl))
                {
                    ViewerStats.GeoMap.GeoBBTree.TraverseMesh((node) =>
                    {
                        if (node.GeometryMesh.ParentModel.Name == ViewerStats.SelectedNode.GeometryMesh.ParentModel.Name && (node.NodeAction & NodeAction.NodeDelete) == NodeAction.NodeDelete)
                        {
                            node.NodeAction ^= NodeAction.NodeDelete;
                        }
                    });
                }
                else if ((ViewerStats.SelectedNode.NodeAction & NodeAction.NodeDelete) == NodeAction.NodeDelete)
                {
                    ViewerStats.SelectedNode.NodeAction ^= NodeAction.NodeDelete;
                    ViewerStats.SelectedMeshComponent.UnsetSelected();
                    ViewerStats.SelectedMeshComponent = null;
                }
            }

            if (s_wasPreviouslyActive && !GUIControl.UIWasMouseAction)
            {
                if (Input.IsRMBPressed)
                {
                    if (!s_mouseDown)
                    {
                        s_mouseDown = true;
                        s_mouseStartX = Input.MouseState.X;
                        s_mouseStartY = Input.MouseState.Y;
                    }
                    else
                    {
                        int dx = s_mouseStartX - Input.MouseState.X;
                        int dy = s_mouseStartY - Input.MouseState.Y;

                        if (dx != 0 || dy != 0)
                        {
                            if (dx != 0)
                                camera.Turn(-dx / 4f);
                            if (dy != 0)
                                camera.Pitch(dy / 4f);

                            Mouse.SetPosition(s_mouseStartX, s_mouseStartY);
                        }
                    }
                }
                else if (Input.WasLMBClicked)
                {
                    if (!ViewerStats.GeoMap?.Loaded ?? true) return;
                    var cursorRay = CalculateCursorRay();

                    CollisionResults results = new CollisionResults(!ViewerSettings.ShowDeleted, false, CollisionIntention.All);
                    cursorRay.Position += (cursorRay.Direction * 2f);
                    var ori = new Vector3F(cursorRay.Position.X, cursorRay.Position.Y, cursorRay.Position.Z);
                    var dirNorm = new Vector3F(cursorRay.Direction.X, cursorRay.Direction.Y, cursorRay.Direction.Z);
                    var dir = ori + new Vector3F(cursorRay.Direction.X, cursorRay.Direction.Y, cursorRay.Direction.Z) * 4000f;


                    vertices.Add(new VertexPositionColor(new Vector3(ori.X, ori.Y, ori.Z), Color.Black));
                    vertices.Add(new VertexPositionColor(new Vector3(dir.X, dir.Y, dir.Z), Color.Black));

                    ray = vertices.ToArray();

                    vertices.Clear();

                    ViewerStats.GeoMap?.CollideWith(new Ray3F(ori, dir, (dir - ori).Length), ref results);
                    if (results.Count > 0)
                    {
                        contact = results.ClosestCollision.ContactPoint;
                        vertices.Add(new VertexPositionColor(new Vector3(results.ClosestCollision.ContactPoint.X, results.ClosestCollision.ContactPoint.Y, results.ClosestCollision.ContactPoint.Z), Color.Purple));
                        vertices.Add(new VertexPositionColor(new Vector3(results.ClosestCollision.ContactPoint.X + 1, results.ClosestCollision.ContactPoint.Y + 1, results.ClosestCollision.ContactPoint.Z + 1), Color.Purple));
                        vertices.Add(new VertexPositionColor(new Vector3(results.ClosestCollision.ContactPoint.X - 1, results.ClosestCollision.ContactPoint.Y - 1, results.ClosestCollision.ContactPoint.Z - 1), Color.Purple));
                        //collides = vertices.ToArray();
                    }
                    else
                    {
                        contact = Vector3F.Zero;
                        collides = null;
                    }

                    if (results.ClosestCollision?.Node != null)
                    {
                        if (ViewerStats.SelectedMeshComponent != null && ViewerStats.SelectedNode.Id != ((GeoBBNode)results.ClosestCollision.Node).Id)
                        {
                            ViewerStats.SelectedMeshComponent.UnsetSelected();
                        }
                        ViewerStats.SelectedMeshComponent = meshComponents[((GeoBBNode)results.ClosestCollision.Node).Id - 1];
                        ViewerStats.SelectedMeshComponent.SetSelected();
                        GuiLogicSample.Instance.SelectedText.SetText(ViewerStats.SelectedNode != null ? ViewerStats.SelectedNode.ToString() : "No selected object");
                        if (m_pressControl)
                        {
                            //ViewerStats.RawNavMesh.AddObject((GeoBBNode)results.ClosestCollision.Node, m_pressShift ? DtArea.NULL : DtArea.WALKABLE);
                        }
                    }
                    else if (ViewerStats.SelectedMeshComponent != null)
                    {
                        ViewerStats.SelectedMeshComponent.UnsetSelected();
                        ViewerStats.SelectedMeshComponent = null;
                    }
                    else
                    {
                        Triangle3F triangle = default;
                        var pos = ViewerStats.GeoMap?.CalculateTerrainCollision(ori.X, ori.Y, ori.Z, dir.X, dir.Y, dir.Z, new Ray3F(ori, dir, (dir - ori).Length), out triangle);
                        if (pos != default && triangle != default)
                        {
                            GuiLogicSample.Instance.SelectedText.SetText(pos.ToString());
                            terrainComponent?.AddSelectedTriangle(triangle, m_pressControl);
                        }
                    }
                } 
                else if (Input.IsLMBPressed)
                {
                    if (!ViewerStats.GeoMap?.Loaded ?? true) return;
                    var cursorRay = CalculateCursorRay();
                    var ori = new Vector3F(cursorRay.Position.X, cursorRay.Position.Y, cursorRay.Position.Z);
                    var dir = ori + (new Vector3F(cursorRay.Direction.X, cursorRay.Direction.Y, cursorRay.Direction.Z) * (ViewerStats.GeoMap != null ? (float)ViewerStats.GeoMap.WorldSize : 50f));
                    Triangle3F triangle = default;
                    var pos = ViewerStats.GeoMap?.CalculateTerrainCollision(ori.X, ori.Y, ori.Z, dir.X, dir.Y, dir.Z, new Ray3F(ori, dir, (dir - ori).Length), out triangle);
                    if (pos != default && triangle != default)
                    {
                        GuiLogicSample.Instance.SelectedText.SetText(pos.ToString());
                        terrainComponent?.AddSelectedTriangle(triangle, m_pressControl);
                    }
                }
                else if (s_mouseDown)
                {
                    s_mouseDown = false;
                }
            }
            s_wasPreviouslyActive = true;

        }

        public void Update(GameTime gameTime)
        {
            if(!GUIControl.UIWasUsed)
                InputEvents();
        }
        public void Draw(BasicEffect basicEffect)
        {
            if (_disableDraw) return;
            basicEffect.EnableDefaultLighting();
            if (ViewerSettings.ShowMesh && meshComponents != null)
            {
                foreach (var mesh in meshComponents)
                {
                    mesh.Draw(basicEffect);
                }
            }
            if (ViewerSettings.ShowTerrain && terrainComponent != null)
            {
                terrainComponent.Draw(basicEffect);
            }
            if (ViewerSettings.ShowZones && zoneComponents != null)
            {
                foreach (var zone in zoneComponents)
                {
                    zone.Draw(basicEffect);
                }
            }
            if(ViewerSettings.ShowNavMesh && navMeshComponent != null)
            {
                navMeshComponent.Draw(basicEffect);
            }
            basicEffect.LightingEnabled = false;
            if (collides != null)
            {
                foreach (EffectPass pass in basicEffect.CurrentTechnique.Passes)
                {
                    pass.Apply();
                    GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, collides, 0, collides.Length / 3);
                }
            }
            if (ray != null)
            {
                foreach (EffectPass pass in basicEffect.CurrentTechnique.Passes)
                {
                    pass.Apply();
                    GraphicsDevice.DrawUserPrimitives(PrimitiveType.LineList, ray, 0, ray.Length / 2);
                }
            }
            if (ViewerSettings.ShowNavMeshGrid && ViewerStats.GeoMap != null)
            {
                // Tiling grid.
                int gw = 0, gh = 0;
                BoundingBox3F box3F;
                if (!ViewerSettings.ShowTerrain)
                {
                    box3F = ViewerStats.GeoMap.BBTree.Root.BoundingBox;
                }
                else
                {
                    box3F = new BoundingBox3F(0f, 0f, 0f, ViewerStats.GeoMap.WorldSize, ViewerStats.GeoMap.WorldSize, ViewerStats.GeoMap.WorldSize);
                }
                CalcGridSize(box3F, out gw, out gh);
                int tw = (gw + (int)ViewerStats.BuildSettings.TileCellSize - 1) / (int)ViewerStats.BuildSettings.TileCellSize;
                int th = (gh + (int)ViewerStats.BuildSettings.TileCellSize - 1) / (int)ViewerStats.BuildSettings.TileCellSize;

                if(points == null || (th + 1) * 2 + (tw + 1) * 2 != points.Length)
                {
                    float size = ViewerStats.BuildSettings.TileCellSize * ViewerStats.BuildSettings.CellSize;

                    Vector3F min = box3F.Min;
                    points = new VertexPositionColor[(th + 1) * 2 + (tw + 1) * 2];
                    int id = 0;
                    for (int i = 0; i <= th; ++i)
                    {
                        points[id++] = new VertexPositionColor(new Vector3(min.X, min.Y + i * size, min.Z), Color.Black);
                        points[id++] = new VertexPositionColor(new Vector3(min.X + tw * size, min.Y + i * size, min.Z), Color.Black);
                    }
                    for (int i = 0; i <= tw; ++i)
                    {
                        points[id++] = new VertexPositionColor(new Vector3(min.X + i * size, min.Y, min.Z), Color.Black);
                        points[id++] = new VertexPositionColor(new Vector3(min.X + i * size, min.Y + th * size, min.Z), Color.Black);
                    }
                }
                foreach (EffectPass pass in basicEffect.CurrentTechnique.Passes)
                {
                    pass.Apply();
                    GraphicsDevice.DrawUserPrimitives(PrimitiveType.LineList, points, 0, points.Length / 2);
                }
            }
        }

        void CalcGridSize(BoundingBox3F bbox, out int w, out int h)
        {
            w = (int)((bbox.Max.X - bbox.Min.X) / ViewerStats.BuildSettings.CellSize + 0.5f);
            h = (int)((bbox.Max.Y - bbox.Min.Y) / ViewerStats.BuildSettings.CellSize + 0.5f);
        }

        // CalculateCursorRay Calculates a world space ray starting at the camera's
        // "eye" and pointing in the direction of the cursor. Viewport.Unproject is used
        // to accomplish this. see the accompanying documentation for more explanation
        // of the math behind this function.
        public Ray CalculateCursorRay()
        {
            var ms = Mouse.GetState();
            Vector2 posCursor = new Vector2(ms.X, ms.Y);
            // create 2 positions in screenspace using the cursor position. 0 is as
            // close as possible to the camera, 1 is as far away as possible.
            Vector3 nearSource = new Vector3(posCursor, 0f);
            Vector3 farSource = new Vector3(posCursor, 1f);

            // use Viewport.Unproject to tell what those two screen space positions
            // would be in world space. we'll need the projection matrix and view
            // matrix, which we have saved as member variables. We also need a world
            // matrix, which can just be identity.
            Vector3 nearPoint = GraphicsDevice.Viewport.Unproject(nearSource,
                camera.Projection, camera.ViewFix, Matrix.Identity);

            Vector3 farPoint = GraphicsDevice.Viewport.Unproject(farSource,
                camera.Projection, camera.ViewFix, Matrix.Identity);

            // find the direction vector that goes from the nearPoint to the farPoint
            // and normalize it....
            Vector3 direction = farPoint - nearPoint;
            direction.Normalize();

            // and then create a new ray using nearPoint as the source.
            return new Ray(nearPoint, direction);
        }

        public void UpdateProjection()
        {
            camera.UpdateProjection();
        }

        public Camera Camera => camera;
    }
    public class KeyStateWatcher
    {
        Keys m_key;
        bool s_down = false;
        public KeyStateWatcher(Keys key)
        {
            m_key = key;
        }

        public bool IsDown(ref KeyboardState kb)
        {
            if (!s_down && kb.IsKeyDown(m_key))
            {
                s_down = true;
                return true;
            }
            else if (s_down && kb.IsKeyUp(m_key))
                s_down = false;
            return false;
        }
    }
}
