using GeoEngineCore.Models;
using GeoLevelEditorCore.Static;
using System;

namespace GeoLevelEditorCore
{
    public static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            using (ViewerStats.LevelViewer = new LevelViewer())
                ViewerStats.LevelViewer.Run();
        }
    }
}
