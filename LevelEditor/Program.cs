using System;
using System.Collections.Generic;
using System.Text;

namespace LevelEditor
{
    public static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            using (var LevelViewer = new EditorViewer())
                LevelViewer.Run();
        }
    }
}
