using GeoEngineCore;
using GeoEngineCore.Models.Geometry;
using MathCore.Geometry3D;
using Microsoft.Win32;
using NavEngineCore.NavMesh;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace GeoEngineViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static string InputPath;
        private ProgramStatus Status = ProgramStatus.Running;
        public MainWindow()
        {
            GeoMeshs.LoadMeshProcess += LoadMeshProcess;
            GeoMeshs.LoadedMeshProcess += LoadedMeshProcess;
            NavMeshBuilder.ProcessTile += LoadTileProcess;
            NavMeshBuilder.CompleteTile += LoadedTile;
            NavMeshBuilder.CompleteTiles += LoadedTile;
            InitializeComponent();
        }
        void LoadMeshProcess(GeometryModel node, float percentage)
        {
            Dispatcher.Invoke(() =>
            {
                pbLoading.Value = percentage;
                this.Title = "Loaded mesh file: " + node.Name;
            });
        }
        void LoadTileProcess(int count, int sucessCount, float percentage)
        {
            Dispatcher.Invoke(() =>
            {
                pbLoading.Value = percentage;
                this.Title = $"Loaded input: {sucessCount}/{count}";
            });
        }
        void LoadedTile()
        {
            Dispatcher.Invoke(() =>
            {
                pbLoading.Value = 0;
                this.Title = "";
            });
        }
        void LoadedMeshProcess(IEnumerable<GeometryModel> nodes)
        {
            Dispatcher.Invoke(() =>
            {
                this.Title = "Loaded mesh files";
                pbLoading.Value = 0;
            });
        }
        private void CheckSaving()
        {
            //if (MeshService.Instance.IsSaving)
            //{
            //    var result = MessageBox.Show("Cancels the save?", "Warning", MessageBoxButton.YesNo);
            //    switch (result)
            //    {
            //        case MessageBoxResult.Yes:
            //            MeshService.Instance.StopSaving();
            //            break;
            //        case MessageBoxResult.No:
            //            break;
            //    }
            //}
        }
        private void ExitClick(object sender, RoutedEventArgs e)
        {
            Status = ProgramStatus.Exiting;
            CheckSaving();
        }
        private void Window_Closed(object sender, EventArgs e)
        {
            Status = ProgramStatus.Exiting;
            CheckSaving();
        }
        private void SaveMesh_Click(object sender, RoutedEventArgs e)
        {
            //if (MeshService.Instance.LoadedMesh)
            //{
            //    Task.Run(() => MeshService.Instance.SaveMesh());
            //    Status = ProgramStatus.Saving;
            //    miCancelSave.Visibility = Visibility.Visible;
            //}
            GeoMeshService.Instance.SaveToObj();
        }
        private void SaveNavMesh_Click(object sender, RoutedEventArgs e)
        {
            //if (MeshService.Instance.LoadedMesh)
            //{
            //    Task.Run(() => MeshService.Instance.SaveMesh());
            //    Status = ProgramStatus.Saving;
            //    miCancelSave.Visibility = Visibility.Visible;
            //}
            NavMeshService.Instance.SaveNavMesh();
        }
        private void CancelSaveMesh_Click(object sender, RoutedEventArgs e)
        {
            //MeshService.Instance.StopSaving();
            Status = ProgramStatus.Running;
        }
        private async void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Geo files (*.geo)|*.geo";
            if (openFileDialog.ShowDialog() == true)
            {
                InputPath = openFileDialog.FileName;
                if (InputPath.Contains("meshs.geo"))
                {
                    await Task.Run(() => GeoMeshs.Instance.Initialize(InputPath));
                    if (GeoMeshService.Instance.LoadedGeoMap)
                    {
                        FrameContent.Content = new PageGeoMap();
                    }
                    else
                    {
                        var result = MessageBox.Show("Open a world geo file to continue!", "Success!", MessageBoxButton.OK, MessageBoxImage.Information);
                        if (result == MessageBoxResult.OK)
                        {
                            OpenFile_Click(sender, e);
                        }
                    }
                }
                else 
                {
                
                    if (GeoMeshs.Instance.Models != null && GeoMeshs.Instance.Models.Count > 0)
                    {
                        await Task.Run(() => 
                        {
                            GeoMeshService.Instance.LoadMap(uint.Parse(Path.GetFileName(InputPath).Split('.')[0]));
                            NavMeshService.Instance.LoadMap(uint.Parse(Path.GetFileName(InputPath).Split('.')[0]));
                            //ZoneMeshService.Instance.LoadMap(uint.Parse(Path.GetFileName(InputPath).Split('.')[0]));
                        });

                        FrameContent.Content = new PageGeoMap();
                    }
                    else
                    {
                        string meshFilePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(InputPath), "meshs.geo");
                        if (File.Exists(meshFilePath))
                        {
                            await Task.Run(() => GeoMeshs.Instance.Initialize(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(InputPath), "meshs.geo")));
                            await Task.Run(() =>
                            {
                                GeoMeshService.Instance.LoadMap(uint.Parse(Path.GetFileName(InputPath).Split('.')[0]));
                                NavMeshService.Instance.LoadMap(uint.Parse(Path.GetFileName(InputPath).Split('.')[0]));
                                //ZoneMeshService.Instance.LoadMap(uint.Parse(Path.GetFileName(InputPath).Split('.')[0]));
                            });
                            FrameContent.Content = new PageGeoMap();
                        }
                        else
                        {
                            var result = MessageBox.Show("Not found \"meshs.geo\" file\nPlease open the \"meshs.geo\"", "Warning!", MessageBoxButton.OK, MessageBoxImage.Warning);
                            if (result == MessageBoxResult.OK)
                            {
                                OpenFile_Click(sender, e);
                            }
                        }
                    }
                }
            }
        }
        enum ProgramStatus
        {
            Running,
            Saving,
            Exiting
        }
    }
}
