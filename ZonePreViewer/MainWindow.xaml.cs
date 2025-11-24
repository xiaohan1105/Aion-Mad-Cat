using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Serialization;
using ZonePreViewer.Models;

namespace ZonePreViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static XmlSerializer _serializer;
        double _size = 3072;
        double _decX, _decY;
        double _mulX, _mulY;
        ClientZones _file;
        Ellipse _point;
        public MainWindow()
        {
            InitializeComponent();
            _serializer = new XmlSerializer(typeof(ClientZones));
            _decX = CanvasMap.Width / _size;
            _decY = CanvasMap.Height / _size;
            _mulX = _size / CanvasMap.Width;
            _mulY = _size / CanvasMap.Height;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _file = (ClientZones)_serializer.Deserialize(new StreamReader(@"D:\Aion-LFP-Project\liveforplay-aion\LiveforPlay\LiveforPlay\bin\Debug\Client\Data\World\client_world_test_server.xml"));
            foreach (var zone in _file.SubZones.Zones)
            {
                Data prePoint = null;
                Data firstPoint = null;
                foreach (var point in zone.PointsInfo.Points.Datas)
                {
                    if(firstPoint == null)
                    {
                        firstPoint = point;
                    }
                    var circle = new Ellipse
                    {
                        Width = 2,
                        Height = 2,
                        Fill = new SolidColorBrush(Colors.Black)
                    };
                    circle.SetValue(Canvas.TopProperty, point.Y * _decY);
                    circle.SetValue(Canvas.LeftProperty, point.X * _decX);
                    CanvasMap.Children.Add(circle);
                    if (prePoint != null)
                    {
                        var line = new Line
                        {
                            X1 = prePoint.X * _decX,
                            X2 = point.X * _decX,
                            Y1 = prePoint.Y * _decY,
                            Y2 = point.Y * _decY,
                            StrokeThickness = 1,
                            Stroke = new SolidColorBrush(Colors.Red)
                        };
                        CanvasMap.Children.Add(line);
                    }
                    prePoint = point;
                }
                var end = new Line
                {
                    X1 = prePoint.X * _decX,
                    X2 = firstPoint.X * _decX,
                    Y1 = prePoint.Y * _decY,
                    Y2 = firstPoint.Y * _decY,
                    StrokeThickness = 1,
                    Stroke = new SolidColorBrush(Colors.Red)
                };
                CanvasMap.Children.Add(end);
            }
            foreach (var zone in _file.Attributes.RadarAreas)
            {
                Data prePoint = null;
                Data firstPoint = null;
                foreach (var point in zone.PointsInfo.Points.Datas)
                {
                    if (firstPoint == null)
                    {
                        firstPoint = point;
                    }
                    var circle = new Ellipse
                    {
                        Width = 2,
                        Height = 2,
                        Fill = new SolidColorBrush(Colors.Blue)
                    };
                    circle.SetValue(Canvas.TopProperty, point.Y * _decY);
                    circle.SetValue(Canvas.LeftProperty, point.X * _decX);
                    CanvasMap.Children.Add(circle);
                    if (prePoint != null)
                    {
                        var line = new Line
                        {
                            X1 = prePoint.X * _decX,
                            X2 = point.X * _decX,
                            Y1 = prePoint.Y * _decY,
                            Y2 = point.Y * _decY,
                            StrokeThickness = 1,
                            Stroke = new SolidColorBrush(Colors.Green)
                        };
                        CanvasMap.Children.Add(line);
                    }
                    prePoint = point;
                }
                var end = new Line
                {
                    X1 = prePoint.X * _decX,
                    X2 = firstPoint.X * _decX,
                    Y1 = prePoint.Y * _decY,
                    Y2 = firstPoint.Y * _decY,
                    StrokeThickness = 1,
                    Stroke = new SolidColorBrush(Colors.Green)
                };
                CanvasMap.Children.Add(end);
            }
            foreach (var npc in _file.NpcInfos.Infos)
            {
                var circle = new Ellipse
                {
                    Width = 2,
                    Height = 2,
                    Fill = new SolidColorBrush(Colors.Green)
                };
                circle.SetValue(Canvas.TopProperty, npc.Pos.Y * _decY);
                circle.SetValue(Canvas.LeftProperty, npc.Pos.X * _decX);
                CanvasMap.Children.Add(circle);
            }
        }

        private void CanvasMap_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point mouse_pos = e.GetPosition(CanvasMap);
            CanvasMap.Children.Remove(_point);
            _point = new Ellipse
            {
                Width = 2,
                Height = 2,
                Fill = new SolidColorBrush(Colors.Black)
            };
            _point.SetValue(Canvas.TopProperty, mouse_pos.Y);
            _point.SetValue(Canvas.LeftProperty, mouse_pos.X);
            CanvasMap.Children.Add(_point);
            LBIn.Content = $"{PointInPolygon((float)(mouse_pos.X * _mulX), (float)(mouse_pos.Y * _mulY))} Pos: {(float)(mouse_pos.X * _mulX)}, {(float)(mouse_pos.Y * _mulY)}";
        }
        public bool PointInPolygon(float X, float Y)
        {
            foreach (var zone in _file.SubZones.Zones)
            {
                    // Get the angle between the point and the
                // first and last vertices.
                int max_point = zone.PointsInfo.Points.Datas.Count - 1;
                float total_angle = GetAngle(
                    zone.PointsInfo.Points.Datas[max_point].X, zone.PointsInfo.Points.Datas[max_point].Y,
                    X, Y,
                    zone.PointsInfo.Points.Datas[0].X, zone.PointsInfo.Points.Datas[0].Y);

                // Add the angles from the point
                // to each other pair of vertices.
                for (int i = 0; i < max_point; i++)
                {
                    total_angle += GetAngle(
                        zone.PointsInfo.Points.Datas[i].X, zone.PointsInfo.Points.Datas[i].Y,
                        X, Y,
                        zone.PointsInfo.Points.Datas[i + 1].X, zone.PointsInfo.Points.Datas[i + 1].Y);
                }
                if (Math.Abs(total_angle) > 1) return true;
            }
                

            // The total angle should be 2 * PI or -2 * PI if
            // the point is in the polygon and close to zero
            // if the point is outside the polygon.
            return false;
        }
        public static float GetAngle(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
        {
            // Get the dot product.
            float dot_product = DotProduct(Ax, Ay, Bx, By, Cx, Cy);

            // Get the cross product.
            float cross_product = CrossProductLength(Ax, Ay, Bx, By, Cx, Cy);

            // Calculate the angle.
            return (float)Math.Atan2(cross_product, dot_product);
        }
        public static float CrossProductLength(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
        {
            // Get the vectors' coordinates.
            float BAx = Ax - Bx;
            float BAy = Ay - By;
            float BCx = Cx - Bx;
            float BCy = Cy - By;

            // Calculate the Z coordinate of the cross product.
            return (BAx * BCy - BAy * BCx);
        }

        // Return the dot product AB · BC.
        // Note that AB · BC = |AB| * |BC| * Cos(theta).
        private static float DotProduct(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
        {
            // Get the vectors' coordinates.
            float BAx = Ax - Bx;
            float BAy = Ay - By;
            float BCx = Cx - Bx;
            float BCy = Cy - By;

            // Calculate the dot product.
            return (BAx * BCx + BAy * BCy);
        }
    }
}
