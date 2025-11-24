using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GeoLevelEditorCore.ContentLoader;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using GeoLevelEditorCore.Static;
using GeoLevelEditorCore.Logic;
using GeoEngineCore.Models;
using GeoLevelEditorCore.Models;
using System.Xml.Serialization;
using NavEngineCore.NavMesh;
using NavEngineCore;
using GeoEngineCore;

namespace GeoLevelEditorCore.HelperSuiteExtension.GUIHelper
{
    public delegate void LoadedDelegate();
    public class GUIContentLoaderModelViewer
    {
        public static LoadedDelegate LoadedDelegate;

        public readonly List<object> ContentArray = new List<object>();
        
        enum buildMode
        { defaultMode, retryWithoutAnimation, retryWithoutTangents, finished, failed };

        public void LoadContentFile(out Task loadTaskOut, ref int pointerPositionInOut, out string filenameOut/*, string path*/)
        {
            Input.MouseLastState = Mouse.GetState();
            Input.MouseState = Mouse.GetState();
            
            string dialogFilter = "Geo files (*.geo)|*.geo;";
            
            string completeFilePath;

            string fileName = null;
            string shortFileName;
            
            //string fileEnding = null;
            OpenFileDialog openFileDialog1 = new OpenFileDialog
            {
                //InitialDirectory = Application.StartupPath,
                Filter = dialogFilter,
                FilterIndex = 1,
                RestoreDirectory = true,
                Multiselect = false
            };

            //"c:\\";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                completeFilePath = openFileDialog1.FileName;
                if (openFileDialog1.SafeFileName != null)
                    fileName = openFileDialog1.SafeFileName;

                //Make it test instead of test.jpg;
                string[] split = fileName.Split('.');

                shortFileName = split[0];

                filenameOut = fileName;
            }
            else
            {
                loadTaskOut = null;
                if(pointerPositionInOut!=-1)
                    ContentArray[pointerPositionInOut] = null;

                filenameOut = "...";

                return;
            }


            if (pointerPositionInOut == -1)
            {
                pointerPositionInOut = ContentArray.Count;
                ContentArray.Add(null);
            }
            else
            {
                if (pointerPositionInOut >= ContentArray.Count)
                    throw new NotImplementedException("Shouldn't be possible, pointer is greater than list.count");
            }

            int position = pointerPositionInOut;

            loadTaskOut = Task.Factory.StartNew(() =>
            {
                if(ViewerStats.GeoMeshs == null || Path.GetDirectoryName(ViewerStats.GeoMeshs.FilePath) != Path.GetDirectoryName(completeFilePath))
                {
                    ViewerStats.GeoMeshs = GeoMeshs.Initialize(Path.Combine(Path.GetDirectoryName(completeFilePath), "meshs.geo"));
                }
                ViewerStats.GeoMap = null;
                GC.Collect();
                if (shortFileName == "meshs.geo") return;
                if (File.Exists(Path.Combine(Path.GetDirectoryName(completeFilePath), $"{shortFileName.Split(".")[0]}.xml")))
                {
                    XmlSerializer ser = new XmlSerializer(typeof(ClientZones));
                    ViewerStats.MapZones = (ClientZones)ser.Deserialize(new StreamReader(Path.Combine(Path.GetDirectoryName(completeFilePath), $"{shortFileName.Split(".")[0]}.xml")));
                }
                if (File.Exists(Path.Combine(Path.GetDirectoryName(completeFilePath), $"{shortFileName.Split(".")[0]}.nav")))
                {
                    ViewerStats.NavMeshLoader = NavMeshLoader.Load(shortFileName.Split(".")[0]);
                    NavMeshBuildSettings buildSettings = NavMeshBuildSettings.Default();
                    AiNavMesh navmesh = new AiNavMesh(buildSettings.TileSize, buildSettings.CellSize);
                    navmesh.AddOrReplaceTiles(ViewerStats.NavMeshLoader.Tiles);
                    ViewerStats.NavMesh = navmesh;
                }
                ViewerStats.GeoMap = new EditorWorldGeo(ViewerStats.GeoMeshs);
                ViewerStats.GeoMap.LoadGeoMap(completeFilePath);
                ViewerStats.GeoMap.Loaded = true;
                LoadedDelegate?.Invoke();
            });

        }
    }
}
