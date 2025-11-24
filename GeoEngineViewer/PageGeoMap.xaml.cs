using GeoEngineCore;
using GeoEngineCore.Models.Geometry;
using HelixToolkit.Wpf;
using MathCore;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GeoEngineViewer
{
    /// <summary>
    /// Interaction logic for PageGeoMap.xaml
    /// </summary>
    public partial class PageGeoMap : Page
    {
        private Dictionary<Model3D, string> Models;
        private Dictionary<Model3D, string> SelectModels;
        private Model3D SelectedModel;
        private Model3D SelectedModelObject;
        private GeometryMesh SelectedObjectMesh;
        private MeshGeometryVisual3D NavMeshGeometry = null;
        private GeometryModel SelectedNode;
        private Label selectedRegionLb;
        private int tableSize, terrainSize;
        public System.Windows.Media.Media3D.Vector3D Camera;
        private Ray3F placedRay;

        private LinesVisual3D rayLine;
        private PointsVisual3D intersectsPoints;
        public PageGeoMap()
        {
            Models = new Dictionary<Model3D, string>();
            SelectModels = new Dictionary<Model3D, string>();
            InitializeComponent();
            //slTableSize.Value = 256;
            GenerateMinMap();
            tableSize = GeoMeshService.Instance.GeoMap.WorldSize;
            terrainSize = GeoMeshService.Instance.TerrainMapSize;
            MyMap.Children.Add(GeoMeshService.Instance.TerrainGeometryModel());
            //var list = ZoneMeshService.Instance.GetNavMeshModel(tableSize);
            //foreach (var item in list)
            //{
            //    MyMap.Children.Add(item);
            //}
            //if (NavMeshService.Instance.LoadedNavMesh)
            //{
            //    if (NavMeshGeometry != null)
            //    {
            //        MyMap.Children.Remove(NavMeshGeometry);
            //    }
            //    NavMeshGeometry = NavMeshService.Instance.GetNavMeshModel(tableSize);
            //    MyMap.Children.Add(NavMeshGeometry);
            //}
            //addCollages();
        }
        private void GenerateMinMap()
        {
            Label mapRegion;
            //int delta = (int)Math.Sqrt(GeoMeshService.Instance.GeoMap.Regions.Count);
            //for (int i = 0; i < delta; i++)
            //{
            //    grMinMap.ColumnDefinitions.Add(new ColumnDefinition());
            //    grMinMap.RowDefinitions.Add(new RowDefinition());
            //}
            //foreach (var region in GeoMeshService.Instance.GeoMap.Regions)
            //{
            //    mapRegion = new Label();
            //    mapRegion.Background = Brushes.Aqua;
            //    mapRegion.Content = region.Key;
            //    mapRegion.BorderBrush = Brushes.Black;
            //    mapRegion.BorderThickness = new Thickness(0.5);
            //    mapRegion.MouseEnter += MapRegionMouseEnter;
            //    mapRegion.MouseLeave += MapRegionMouseLeave;
            //    mapRegion.HorizontalAlignment = HorizontalAlignment.Stretch;
            //    mapRegion.VerticalAlignment = VerticalAlignment.Stretch;
            //    mapRegion.HorizontalContentAlignment = HorizontalAlignment.Center;
            //    mapRegion.VerticalContentAlignment = VerticalAlignment.Center;
            //    mapRegion.MouseLeftButtonUp += RegionMapMouseLeftButtonUp;
            //    int x = (int)(region.Value.BoundingBox.Min.X / RegionHelper.Instance.RegionSize);
            //    int y = (int)(region.Value.BoundingBox.Min.Y / RegionHelper.Instance.RegionSize);
            //    mapRegion.SetValue(Grid.RowProperty, x);
            //    mapRegion.SetValue(Grid.ColumnProperty, y);

            //    grMinMap.Children.Add(mapRegion);

            //    if (region.Key == GeoMeshService.Instance.Region.RegionId)
            //    {
            //        selectedRegionLb = mapRegion;
            //        selectedRegionLb.BorderThickness = new Thickness(3);
            //        selectedRegionLb.BorderBrush = Brushes.Red;
            //    }
            //}
        }
        private void RegionMapMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            //if (selectedRegionLb != null)
            //{
            //    if (selectedRegionLb == sender)
            //    {
            //        return;
            //    }
            //    selectedRegionLb.BorderThickness = new Thickness(0.5);
            //    selectedRegionLb.BorderBrush = Brushes.Black;
            //}
            //selectedRegionLb = (Label)sender;
            //GeoMeshService.Instance.SelectRegion(int.Parse(selectedRegionLb.Content.ToString()));
            //selectedRegionLb.BorderThickness = new Thickness(3);
            //selectedRegionLb.BorderBrush = Brushes.Red;
            //MyMap.Children.Clear();
            //MyMap.Children.Add(GeoMeshService.Instance.TerrainGeometryModel());
            //addCollages();
        }
        private void MapRegionMouseEnter(object sender, MouseEventArgs e)
        {
            if (selectedRegionLb != null && selectedRegionLb.Content != ((Label)(sender)).Content)
                ((Label)(sender)).BorderThickness = new Thickness(1.5);
        }
        private void MapRegionMouseLeave(object sender, MouseEventArgs e)
        {
            if (selectedRegionLb != null && selectedRegionLb.Content != ((Label)(sender)).Content)
                ((Label)(sender)).BorderThickness = new Thickness(0.5);
        }
        private void hVp3DMouseDown(object sender, MouseButtonEventArgs e)
        {
            // Get the mouse's position relative to the viewport.
            Point mouse_pos = e.GetPosition(hVp3D);

            // Perform the hit test.
            HitTestResult result = VisualTreeHelper.HitTest(hVp3D, mouse_pos);

            // Display information about the hit.
            RayMeshGeometry3DHitTestResult mesh_result = result as RayMeshGeometry3DHitTestResult;
            if (mesh_result != null)
            {
                if (Models.ContainsKey(mesh_result.ModelHit))
                {
                    var geoRegion = GeoMeshService.Instance.GeoMap;
                    string name = Models[mesh_result.ModelHit];
                    if (name.StartsWith("child"))
                    {
                        string[] nameS = name.Split('_');
                        nameS[0] = null;
                        name = String.Join('_', nameS).Substring(1);
                    }
                    foreach (var regionObject in geoRegion.MapGeoObjects)
                    {
                        if (regionObject.Name == name)
                        {
                            SelectedModel = mesh_result.ModelHit;
                            SelectedNode = GeoMeshs.Instance.Models[regionObject.Name];
                            lbDPreviewDetail.Text = SelectedNode.Name;
                            lbPos.Content = $"{regionObject.Matrix.M41}, {regionObject.Matrix.M42}, {regionObject.Matrix.M43}";
                            MyObj.Children.Clear();
                            SelectModels.Clear();
                            foreach (var geometryMesh in SelectedNode.GeometryMeshs)
                            {
                                Transform3F transform = new Transform3F(Transform3F.Identity);
                                transform.Matrix.M14 += (tableSize / 2f);
                                transform.Matrix.M24 += (tableSize / 2f);
                                var model = GeoMeshService.Instance.GetMesh(geometryMesh, transform, geometryMesh.CollisionFlags);
                                BoundingBoxVisual3D box = new BoundingBoxVisual3D();
                                var extent = geometryMesh.BoundingBox.Extent;
                                var min = geometryMesh.BoundingBox.Min;
                                box.BoundingBox = new Rect3D(min.X, min.Y, min.Z, extent.X, extent.Y, extent.Z);
                                model.Children.Add(box);
                                SelectModels.Add(model.Model, geometryMesh.Name);
                                MyObj.Children.Add(model);
                            }
                            SelectedObjectMesh = SelectedNode.GeometryMeshs[0];
                            SelectedModelObject = ((MeshGeometryVisual3D)MyObj.Children[0]).Model;
                            if (SelectModels.Count > 1)
                            {
                                ((GeometryModel3D)SelectedModelObject).Material = MaterialHelper.CreateMaterial(Colors.Chocolate);
                            }
                            tbMyObjectId.Text = "1";
                            UpdateCollusions();
                            break;
                        }
                    }
                }
            }
        }
        private void hVp3DPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (SelectModels != null && SelectModels.Count > 1)
            {
                // Get the mouse's position relative to the viewport.
                Point mouse_pos = e.GetPosition(hVp3DPreview);

                // Perform the hit test.
                HitTestResult result = VisualTreeHelper.HitTest(hVp3DPreview, mouse_pos);

                // Display information about the hit.
                RayMeshGeometry3DHitTestResult mesh_result = result as RayMeshGeometry3DHitTestResult;

                if (mesh_result != null)
                {
                    if (SelectModels.ContainsKey(mesh_result.ModelHit) && SelectedNode != null)
                    {
                        ((GeometryModel3D)SelectedModelObject).Material = MaterialHelper.CreateMaterial(GeoMeshService.Instance.GetColor(SelectedObjectMesh.CollisionFlags));
                        SelectedModelObject = mesh_result.ModelHit;
                        string name = SelectModels[SelectedModelObject];
                        int i = 1;
                        foreach (var model in SelectedNode.GeometryMeshs)
                        {
                            if (model.Name == name)
                            {
                                SelectedObjectMesh = model;
                                tbMyObjectId.Text = i.ToString();
                                UpdateCollusions();
                                //tbMaterialId.Text = model.materialId.ToString();
                                ((GeometryModel3D)SelectedModelObject).Material = MaterialHelper.CreateMaterial(Colors.Chocolate);
                                break;
                            }
                            i++;
                        }
                    }
                }
            }
        }
        private void tbMaterialId_LostFocus(object sender, RoutedEventArgs e)
        {
            //SelectedObjectMesh.materialId = byte.Parse(tbMaterialId.Text);
            //MeshService.Instance.setMaterialId(SelectedMeshFile.fileName, SelectedObjectMesh.id, SelectedObjectMesh.materialId);
        }
        private void cbNone_Click(object sender, RoutedEventArgs e)
        {
            //CheckBox cb = (CheckBox)sender;
            //switch (cb.Name)
            //{
            //    case "cbNone":
            //        if (cb.IsChecked == true)
            //            SelectedObjectMesh.CollisionFlags = 0;
            //        break;
            //    case "cbPhy":
            //        if (cb.IsChecked == true)
            //            SelectedObjectMesh.CollisionFlags |= 1;
            //        else
            //            SelectedObjectMesh.CollisionFlags ^= 1;
            //        break;
            //    case "cbMat":
            //        if (cb.IsChecked == true)
            //            SelectedObjectMesh.CollisionFlags |= 2;
            //        else
            //            SelectedObjectMesh.CollisionFlags ^= 2;
            //        break;
            //    case "cbSkill":
            //        if (cb.IsChecked == true)
            //            SelectedObjectMesh.CollisionFlags |= 4;
            //        else
            //            SelectedObjectMesh.CollisionFlags ^= 4;
            //        break;
            //    case "cbWalk":
            //        if (cb.IsChecked == true)
            //            SelectedObjectMesh.CollisionFlags |= 8;
            //        else
            //            SelectedObjectMesh.CollisionFlags ^= 8;
            //        break;
            //    case "cbDoor":
            //        if (cb.IsChecked == true)
            //            SelectedObjectMesh.CollisionFlags |= 16;
            //        else
            //            SelectedObjectMesh.CollisionFlags ^= 16;
            //        break;
            //    case "cbEvent":
            //        if (cb.IsChecked == true)
            //            SelectedObjectMesh.CollisionFlags |= 32;
            //        else
            //            SelectedObjectMesh.CollisionFlags ^= 32;
            //        break;
            //    case "cbMove":
            //        if (cb.IsChecked == true)
            //            SelectedObjectMesh.CollisionFlags |= 64;
            //        else
            //            SelectedObjectMesh.CollisionFlags ^= 64;
            //        break;
            //}
            ////MeshService.Instance.setCollisionIntention(SelectedMeshFile.fileName, SelectedObjectMesh.id, SelectedObjectMesh.collisionIntention);
            //UpdateCollusions();
            //if (SelectModels.Count == 1)
            //    ((GeometryModel3D)SelectedModelObject).Material = MaterialHelper.CreateMaterial(GeoMeshService.Instance.GetColor(SelectedObjectMesh.CollisionFlags));

            //string name;
            //foreach (MeshGeometryVisual3D item in MyMap.Children)
            //{
            //    if (Models.ContainsKey(item.Model))
            //    {
            //        name = Models[item.Model];
            //        if (name == SelectedObjectMesh.Name)
            //        {
            //            item.Material = MaterialHelper.CreateMaterial(GeoMeshService.Instance.GetColor(SelectedObjectMesh.CollisionFlags));
            //        }
            //    }
            //}
            //GeoMeshService.Instance.SetCollusion(SelectedObjectMesh.Name, SelectedObjectMesh.CollisionFlags);
        }
        private void UpdateCollusions()
        {
            if (SelectedObjectMesh == null) return;
            setNullCollusions();
            if (SelectedObjectMesh.CollisionFlags == 0)
            {
                cbNone.IsChecked = true;
            }
            else
            {
                for (int i = 0; i < 7; i++)
                {
                    //switch ((1 << i) & SelectedObjectMesh.CollisionFlags)
                    //{
                    //    case 1:
                    //        cbPhy.IsChecked = true;
                    //        break;
                    //    case 2:
                    //        cbMat.IsChecked = true;
                    //        break;
                    //    case 4:
                    //        cbSkill.IsChecked = true;
                    //        break;
                    //    case 8:
                    //        cbWalk.IsChecked = true;
                    //        break;
                    //    case 16:
                    //        cbDoor.IsChecked = true;
                    //        break;
                    //    case 32:
                    //        cbEvent.IsChecked = true;
                    //        break;
                    //    case 64:
                    //        cbMove.IsChecked = true;
                    //        break;
                    //}
                }
            }
        }
        private void setNullCollusions()
        {
            cbNone.IsChecked = false;
            cbPhy.IsChecked = false;
            cbMat.IsChecked = false;
            cbSkill.IsChecked = false;
            cbWalk.IsChecked = false;
            cbDoor.IsChecked = false;
            cbEvent.IsChecked = false;
            cbMove.IsChecked = false;
        }
        private async void GenNav_Click(object sender, RoutedEventArgs e)
        {
            if(NavMeshGeometry != null)
            {
                MyMap.Children.Remove(NavMeshGeometry);
            }
            await Task.Run(() => NavMeshService.Instance.GenerateNavMesh());
            NavMeshGeometry = NavMeshService.Instance.GetNavMeshModel(tableSize);
            MyMap.Children.Add(NavMeshGeometry);
        }
        private void PlaceRay_Click(object sender, RoutedEventArgs e)
        {
            if (rayLine != null)
            {
                MyMap.Children.Remove(rayLine);
            }
            string[] coor = tbStart.Text.Split(',');
            Vector3F start = new Vector3F(float.Parse(coor[0]), float.Parse(coor[1]), float.Parse(coor[2]));
            coor = tbEnd.Text.Split(',');
            Vector3F end = new Vector3F(float.Parse(coor[0]), float.Parse(coor[1]), float.Parse(coor[2]));
            placedRay = new Ray3F(start, end, (end - start).Length);
            rayLine = new LinesVisual3D();
            rayLine.Points.Add(new Point3D(placedRay.Origin.X - tableSize / 2f, placedRay.Origin.Y - tableSize / 2f, placedRay.Origin.Z));
            rayLine.Points.Add(new Point3D(placedRay.Direction.X - tableSize / 2f, placedRay.Direction.Y - tableSize / 2f, placedRay.Direction.Z));
            rayLine.Color = Colors.Black;
            MyMap.Children.Add(rayLine);
        }

        private void Intersects_Click(object sender, RoutedEventArgs e)
        {
            if (rayLine == null) return;

            if (intersectsPoints != null)
            {
                MyMap.Children.Remove(intersectsPoints);
            }
            CollisionResults results = new CollisionResults(CollisionIntention.All);
            GeoMeshService.Instance.GeoMap.CollideWith(placedRay, ref results);
            intersectsPoints = new PointsVisual3D();
            intersectsPoints.Color = Colors.Magenta;
            intersectsPoints.Size = 7;
            foreach (var points in results.Results)
            {
                Vector3F vector = points.ContactPoint;
                intersectsPoints.Points.Add(new Point3D(vector.X - tableSize / 2f, vector.Y - tableSize / 2f, vector.Z));
            }
            MyMap.Children.Add(intersectsPoints);
        }
        private void Height_Click(object sender, RoutedEventArgs e)
        {
            if (rayLine == null) return;

            if (intersectsPoints != null)
            {
                MyMap.Children.Remove(intersectsPoints);
            }

            string[] coor = tbStart.Text.Split(',');
            Vector3F start = new Vector3F(float.Parse(coor[0]), float.Parse(coor[1]), float.Parse(coor[2]));

            float Z = GeoMeshService.Instance.GeoMap.GetZ(start.X, start.Y);

            intersectsPoints = new PointsVisual3D();
            intersectsPoints.Color = Colors.Magenta;
            intersectsPoints.Size = 7;

            Vector3F vector = new Vector3F(start.X, start.Y, Z);
            intersectsPoints.Points.Add(new Point3D(vector.X - tableSize / 2f, vector.Y - tableSize / 2f, vector.Z));

            MyMap.Children.Add(intersectsPoints);
        }

        private void addCollages()
        {
            IEnumerable<MeshGeometryVisual3D> _models = GeoMeshService.Instance.GeometryModels(out Models);
            foreach (var model in _models)
            {
                MyMap.Children.Add(model);
            }
        }
    }
}
