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

namespace GeoLevelEditorCore.GUI.Helper
{
    public delegate void LoadedDelegate();
    public class GUIContentLoader
    {
        public static LoadedDelegate LoadedDelegate;

        private ContentManager _contentManager;

        public readonly List<object> ContentArray = new List<object>();

        enum buildMode
        { defaultMode, retryWithoutAnimation, retryWithoutTangents, finished, failed };


        public void Load(ContentManager contentManager)
        {
            _contentManager = new ThreadSafeContentManager(contentManager.ServiceProvider) { RootDirectory = "Content" };
        }

        public void LoadContentFile(out Task loadTaskOut, ref int pointerPositionInOut, out string filenameOut/*, string path*/)
        {
            string dialogFilter = "All files(*.*) | *.*", pipeLineFile; //= "All files(*.*) | *.*";

            //filenameOut = "...";

            string completeFilePath;

            string fileName = null;
            string copiedFilePath = null;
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
                string[] split = fileName.Split(new[] { '.' });

                shortFileName = split[0];
                //fileEnding = split[1];

                if (fileName != null)
                    copiedFilePath = Application.StartupPath + "/" + fileName;

                filenameOut = fileName;
            }
            else
            {
                loadTaskOut = null;
                if (pointerPositionInOut != -1)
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
                //Copy file to directory
                {
                    try
                    {
                        if (copiedFilePath != null)
                            File.Copy(completeFilePath, copiedFilePath);
                    }
                    catch (Exception e)
                    {
                        Debug.WriteLine(e.Message);
                    }
                    if (!File.Exists(copiedFilePath)) return;
                }

                //string MGCBpathDirectory = Application.StartupPath + "/Content/MGCB/";
                string mgcbPathExe = Application.StartupPath + "/Content/MGCB/mgcb.exe";

                completeFilePath = completeFilePath.Replace("\\", "/");

                buildMode mode = buildMode.defaultMode;

                string path = Application.StartupPath + "\\Content\\Runtime\\Textures\\" + shortFileName;
                File.Delete(path + ".xnb");

                //We should delete the generated .xnb file in the directory now

                if (copiedFilePath != null)
                    File.Delete(copiedFilePath);


            });

        }
    }
}
